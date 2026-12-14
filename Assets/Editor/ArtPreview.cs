using System.IO;
using Math=System.Math;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DesktopRogue
{
    // Render the actual pixel layer in isolation, without entering play mode or opening a save.
    internal static class ArtPreview
    {
        [MenuItem("Ember Hollow/Export Storybook")]
        public static void Storybook()
        {
            GameContent.Load();
            Directory.CreateDirectory("Logs");
            Showcase();
            var view=new PixelScene(PixelScene.PrintScale);
            var game=new Game(1604){ Intro=false, Time=2.5f, Invincible=0 };
            view.NightSky();
            Save("Moon",view.RasterWidth,view.RasterHeight,view.Frame);
            void Render(string name)
            {
                view.Draw(game);
                Save(name,view.RasterWidth,view.RasterHeight,view.Frame);
            }
            // Export only painted layers. In play, text is drawn separately by GameLabels.
            void Strip(string label,int start,int height)
            {
                var pixels=new uint[height*view.Scale*view.RasterWidth];
                System.Array.Copy(view.Frame,(PixelScene.Height-start-height)*view.Scale*view.RasterWidth,pixels,0,pixels.Length);
                Save(label,view.RasterWidth,height*view.Scale,pixels);
            }
            game.State=Phase.Select;
            Render("Party");
            Strip("Cast",68,88);
            game.State=Phase.Playing;
            game.Player=Room.Center;
            game.Here=game.Rooms.First(r=>r.Kind==RoomKind.Battle && r.Shape==RoomShape.Standard);
            Render("Battle");
            Strip("Cellar",33,249);
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<40;i++) { game.Time+=.016f; view.Draw(game); }
            File.WriteAllText("Logs/ArtTiming.txt",(watch.Elapsed.TotalMilliseconds/40).ToString());
            var scout=new Game(1604,Hero.Weaver){ Intro=false, Invincible=0 };
            scout.Here=scout.Rooms.First(r=>r.Kind==RoomKind.Battle && r.Shape==RoomShape.Elbow);
            scout.Player=new V(240-scout.Here.PanX,168-scout.Here.PanY);
            view.Draw(scout);
            Strip("Turning",33,249);
            game.Player=new V(145,190);
            foreach(var kind in new[]{RoomKind.Boss,RoomKind.Bazaar,RoomKind.Eclipse})
            {
                game.Here=game.Rooms.Single(r=>r.Kind==kind);
                Render("Paint"+kind);
            }
        }

        [MenuItem("Ember Hollow/Export Room Previews")]
        public static void Export()
        {
            GameContent.Load();
            Directory.CreateDirectory("Logs");
            var view=new PixelScene();
            var game=new Game(1604) { Intro=false, Time=2.5f };
            Poses(view);
            Showcase();
            Directions(view);
            Creatures(view);
            var facades=new uint[840*264];
            Wall(view,game,facades);
            var keepers=new uint[720*576];
            var patrols=new uint[900*180];
            Patrol(view,game,patrols);
            Keeper(view,game,keepers);
            foreach(var kind in new[]{RoomKind.Spring,RoomKind.Forge,RoomKind.Observatory,RoomKind.Bazaar,RoomKind.Eclipse,RoomKind.Shop,RoomKind.Sentinel})
            {
                game.Here=game.Rooms.Single(r=>r.Kind==kind);
                game.Player=kind==RoomKind.Bazaar?new V(240,210):new V(178,210);
                Capture(view,game,kind.ToString());
            }
            game.Player=Room.Center;
            game.Here=game.Rooms[0];
            Capture(view,game,"start");
            foreach(RoomShape shape in System.Enum.GetValues(typeof(RoomShape)))
            {
                var room=game.Rooms.First(r=>r.Kind==RoomKind.Battle && r.Shape==shape);
                game.Here=room;
                game.Player=room.Clockwork?new V(204,195):shape==RoomShape.Elbow?Room.Center:new V(240-room.PanX,168-room.PanY);
                if(room.Clockwork) game.RoomTime=2.55f;
                Capture(view,game,shape.ToString());
            }
            foreach(var r in game.Rooms) { r.Visited=true; if(r.Kind==RoomKind.Observatory) r.Sealed=false; }
            game.Here=game.Rooms.First(r=>r.Shape==RoomShape.Elbow);
            game.State=Phase.Atlas;
            Capture(view,game,"Floor");
            // Visit each palette using the same portals as a normal run.
            for(int branch=0;branch<=1;branch++)
            {
                game=new Game(1604,Hero.Frost);
                while(game.Floor<Catalog.LastFloor)
                {
                    game.Here=game.Rooms.Single(r=>r.Kind==RoomKind.Boss);
                    game.Here.Enemies[0].Hp=0;
                    game.Tick(default,default,false);
                    for(int i=0;i<40;i++) game.Tick(default,default,false);
                    game.Player=game.Here.Drops[branch].Pos;
                    int floor=game.Floor;
                    game.Tick(new V(1,0),default,false);
                    if(game.Floor!=floor+1) throw new System.InvalidOperationException("Preview portal");
                    game.Intro=false;
                    game.Here=game.Rooms.First(r=>r.Kind==RoomKind.Battle && r.Shape==RoomShape.Standard);
                    game.Player=Room.Center;
                    Capture(view,game,game.Location.ToString());
                    Wall(view,game,facades);
                    if(branch==0) Patrol(view,game,patrols);
                    Keeper(view,game,keepers);
                }
            }
            Save("Patrols",900,180,patrols);
            Save("Facades",840,264,facades);
            Save("Keepers",720,576,keepers);
        }

        static void Patrol(PixelScene view,Game g,uint[] frame)
        {
            var previous=g.Here;
            var player=g.Player;
            g.Here=g.Rooms.Single(r=>r.Kind==RoomKind.Sentinel);
            g.Player=new V(110,198);
            view.Draw(g);
            for(int y=0;y<180;y++)
            for(int x=0;x<180;x++)
                frame[y*900+(g.Floor-1)*180+x]=x<3?0xff201713:
                    view.Frame[(PixelScene.Height-196+y/3)*480+210+x/3];
            g.Player=player;
            g.Here=previous;
        }

        static void Keeper(PixelScene view,Game g,uint[] pixels)
        {
            var previous=g.Here;
            V player=g.Player;
            g.Here=g.Rooms.Single(r=>r.Kind==RoomKind.Boss);
            g.Player=new V(111,168);
            var keeper=g.Here.Enemies.Single();
            keeper.Ascended=true;
            keeper.AwakenedAt=g.Time-1.4f;
            view.Draw(g);
            keeper.Ascended=false;
            int i=(int)g.Location;
            for(int y=0;y<192;y++)
            for(int x=0;x<240;x++)
                pixels[((2-i/3)*192+y)*720+i%3*240+x]=x<3 || y<3?0xff201713:
                    view.Frame[(PixelScene.Height-198+y/3)*480+200+x/3];
            g.Here=previous;
            g.Player=player;
        }

        static void Save(string name,int w,int h,uint[] pixels)
        {
            var image=new Texture2D(w,h,TextureFormat.RGBA32,false);
            try
            {
                image.SetPixelData(pixels,0);
                image.Apply(false,false);
                File.WriteAllBytes("Logs/Room-"+name+".png",image.EncodeToPNG());
            }
            finally { Object.DestroyImmediate(image); }
        }

        static void Wall(PixelScene view,Game g,uint[] pixels)
        {
            g.Here=g.Rooms[0];
            view.Draw(g);
            int i=(int)g.Location;
            for(int y=0;y<88;y++)
            for(int x=0;x<280;x++)
                pixels[((2-i/3)*88+y)*840+i%3*280+x]=x<3 || y<3?0xff201713:
                    view.Frame[(PixelScene.Height-77+y/2)*480+57+x/2];
        }

        static void Creatures(PixelScene view)
        {
            const int w=720,h=288;
            var pixels=new uint[w*h];
            var g=new Game(36){Intro=false};
            g.Player=new V(128,166);
            int i=0;
            foreach(Monster kind in System.Enum.GetValues(typeof(Monster)))
            {
                if(kind==Monster.Keeper) continue;
                g.Here.Enemies.Clear();
                g.Here.Enemies.Add(new Enemy(kind,Room.Center,1,1));
                for(int j=0;j<4;j++)
                {
                    g.Time=j*.125f;
                    view.Draw(g);
                    for(int y=0;y<96;y++)
                    for(int x=0;x<60;x++)
                    {
                        int u=i%3*240+j*60+x,v=(2-i/3)*96+y;
                        pixels[v*w+u]=x<3 && j==0 || y<3?0xff201713:
                            view.Frame[(PixelScene.Height-182+y/2)*480+225+x/2];
                    }
                }
                i++;
            }
            Save("Creatures",w,h,pixels);
        }

        static void Directions(PixelScene view)
        {
            const int size=120,width=8*size;
            var pixels=new uint[width*6*size];
            for(int h=0;h<6;h++)
            for(int i=0;i<8;i++)
            {
                var g=new Game(31,(Hero)h){Intro=false,Invincible=0};
                V v=new V(1,0).Turn(i*.78539816f);
                v=new V(Math.Sign(Math.Round(v.X,2)),Math.Sign(Math.Round(v.Y,2)));
                g.Tick(v,default,false);
                g.Player=Room.Center;
                view.Draw(g);
                for(int y=0;y<size;y++)
                for(int x=0;x<size;x++)
                    pixels[((5-h)*size+y)*width+i*size+x]=x<3 || y<3?0xff201713:
                        view.Frame[(PixelScene.Height-187+y/3)*480+220+x/3];
            }
            Save("Directions",width,size*6,pixels);
        }

        static void Showcase()
        {
            var view=new PixelScene(4);
            var g=new Game(32){Intro=false};
            const int cell=72,w=cell*13,h=cell*5;
            var pixels=new uint[w*h];
            for(int i=0;i<65;i++)
            {
                int id=i<50?i:i-50;
                for(int y=0;y<cell;y++)
                for(int x=0;x<cell;x++)
                    view.Frame[y*view.RasterWidth+x]=x<2 || y<2?0xff201412:
                        i>=50?0xff453452:(i/13+i)%2==0?0xff402c39:0xff352534;
                view.Icon(id,i>=50,9,PixelScene.Height-9,1);
                for(int y=0;y<cell;y++)
                    System.Array.Copy(view.Frame,y*view.RasterWidth,pixels,((4-i/13)*cell+y)*w+i%13*cell,cell);
            }
            Save("Items",w,h,pixels);
            view=new PixelScene();
            g.Book=-1;
            foreach(var item in new[]{Relic.Crown,Relic.Halo,Relic.Mail,Relic.Ruby,Relic.Quill})
                g.Inventory[(int)item]=1;
            g.Here=g.Rooms.First(r=>r.Kind==RoomKind.Shrine);
            g.Invincible=0;
            Capture(view,g,"Gear");
        }

        static void Poses(PixelScene view)
        {
            const int cell=40,scale=4,size=cell*scale*6;
            var image=new Texture2D(size,size,TextureFormat.RGBA32,false);
            var pixels=new uint[size*size];
            try
            {
                for(int row=0;row<6;row++)
                {
                    var g=new Game(23,(Hero)row) { Intro=false, Invincible=0, Aim=new V(1,0) };
                    for(int col=0;col<6;col++)
                    {
                        g.Walking=col>0 && col<5;
                        g.Time=col==0?0:PixelScene.StepPreviewTime(g.Character,col-1);
                        if(col==5) g.Tick(default,new V(1,0),false);
                        view.Draw(g);
                        for(int y=0;y<cell*scale;y++)
                        for(int x=0;x<cell*scale;x++)
                        {
                            int u=col*cell*scale+x,v=(5-row)*cell*scale+y;
                            int src=(PixelScene.Height-184+y/scale)*PixelScene.Width+220+x/scale;
                            pixels[v*size+u]=x<scale || y<scale?0xff201713:view.Frame[src];
                        }
                    }
                }
                image.SetPixelData(pixels,0);
                image.Apply(false,false);
                File.WriteAllBytes("Logs/Room-Poses.png",image.EncodeToPNG());
            }
            finally { Object.DestroyImmediate(image); }
        }

        static void Capture(PixelScene view,Game game,string label)
        {
            view.Draw(game);
            const int width=PixelScene.Width*2,height=(282-33)*2;
            var image=new Texture2D(width,height,TextureFormat.RGBA32,false);
            try
            {
                var frame=new uint[width*height];
                for(int y=0;y<height;y++)
                for(int x=0;x<width;x++)
                    frame[y*width+x]=view.Frame[(PixelScene.Height-282+y/2)*PixelScene.Width+x/2];
                image.SetPixelData(frame,0);
                image.Apply(false,false);
                File.WriteAllBytes("Logs/Room-"+label+".png",image.EncodeToPNG());
            }
            finally { Object.DestroyImmediate(image); }
        }
    }
}
