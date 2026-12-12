using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DesktopRogue
{
    // Render the actual pixel layer in isolation, without entering play mode or opening a save.
    internal static class ArtPreview
    {
        [MenuItem("Ember Hollow/Export Room Previews")]
        public static void Export()
        {
            GameContent.Load();
            Directory.CreateDirectory("Logs");
            var view=new PixelScene();
            var game=new Game(1604) { Intro=false, Time=2.5f };
            Capture(view,game,"start");
            foreach(RoomShape shape in System.Enum.GetValues(typeof(RoomShape)))
            {
                var room=game.Rooms.First(r=>r.Kind==RoomKind.Battle && r.Shape==shape);
                game.Here=room;
                game.Player=shape==RoomShape.Elbow?Room.Center:new V(240-room.PanX,168-room.PanY);
                Capture(view,game,shape.ToString());
            }
            foreach(var r in game.Rooms) r.Visited=true;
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
                }
            }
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
