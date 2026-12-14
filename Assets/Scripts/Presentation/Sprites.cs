using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        void DrawPlayer(Game game)
        {
            int x = (int)game.Player.X, y = (int)game.Player.Y;
            Glow(x,y,29,0xffb651);
            Oval(x+3,y+7,13,5,Ink,83);
            Oval(x,y+6,10,4,Ink,181);
            int trim=game.Stats.Color;
            x-=(int)Math.Round(game.Facing.X*game.Recoil*2);
            y-=(int)Math.Round(game.Facing.Y*game.Recoil*2);
            V look=game.Look.Squared>0?game.Look:game.Aim;
            int side=look.X<0?1:-1;
            if(game.Flinch>0)
            {
                float t=game.Flinch*4;
                if(!Calm) { x-=(int)(look.X*4*t); y-=(int)(3*Math.Sin(t*Math.PI)); }
                for(int i=0;i<8;i++)
                {
                    V ray=new V(13+(1-t)*12,0).Turn(i*.785398f);
                    Box(x+(int)ray.X-1,y+(int)ray.Y-1,3,3,game.Guarded?Mint:Red,(int)(235*t));
                }
            }
            if(game.Invincible>0 && !game.Intro && (Calm || (int)(game.Time*14)%2==0))
                Oval(x,y-4,13,13,Mint,92);
            if(game.Ready)
                for(int i=0;i<4;i++)
                {
                    V star=new V(16,0).Turn(game.Time*2+i*1.5708f);
                    At(x+star.X,y+star.Y).Star(0,0,2,Gold);
                }
            int frame=(int)(game.Time*(game.Walking?Cadence[(int)game.Character]:4));
            HeroFrame(game,x,y,frame);
            Wear(game,x,y,side);
            if(game.Recoil>0)
            {
                V muzzle=game.Player+game.Facing*13;
                int mx=(int)muzzle.X,my=(int)muzzle.Y;
                int length=1+(int)(5*game.Recoil);
                Glow(mx,my,length+4,trim);
                Box(mx-length,my,2*length+1,1,Gold);
                Box(mx,my-length,1,2*length+1,0xffffff);
            }
            if (game.Shield > 0 || game.Invincible > 1.16f)
                Ring(x,y,15,0x8fb5ff);
        }

        void DrawEnemy(Enemy enemy, Game game)
        {
            int x = (int)enemy.Pos.X, y = (int)enemy.Pos.Y;
            bool boss = enemy.Kind == Monster.Keeper;
            int r = enemy.Radius;
            Oval(x+2,y+r,r+3,5,Ink,97);
            Oval(x,y+r-2,r,4,Ink,177);
            int frame=enemy.Frozen>0?0:(int)(game.Time*8)%4;
            y+=boss?(int)(2*Math.Sin(game.Time*5+x))-2:StepOffset[frame]/2-2;
            if(!boss && enemy.Hp<enemy.MaxHp)
            {
                Box(x-8,y-16,16,3,Ink);
                Box(x-7,y-15,Math.Max(1,14*enemy.Hp/enemy.MaxHp),1,Red);
            }
            if(boss && enemy.Ascended)
                Awaken(game.Location,x,y,game.Time-enemy.AwakenedAt);
            if(enemy.Dash>0)
                for(int k=1;k<=3;k++)
                {
                    V trail=enemy.Pos-enemy.Velocity*(.04f*k);
                    Oval((int)trail.X,(int)trail.Y,r,r,Red,100-k*22);
                }
            if (enemy.Windup > 0)
            {
                for (int i = 1; i <= 15; i++)
                {
                    var p = enemy.Pos + enemy.Velocity * (.035f*i);
                    if (game.Here.Inside(p,1))
                        Box((int)p.X,(int)p.Y,3,2,Red);
                }
                x += (int)(2*Math.Sin(game.Time*55));
            }
            bool hit = !Calm && (enemy.Flash > 0 || (enemy.Windup > 0 && (int)(game.Time*12)%2 == 0));
            if(Calm && enemy.Windup>0) Ring(x,y,r+2,Red);
            if (enemy.Chill>0) Box(x-6,y+r+1,12,2,0x79e9ff);
            if(!boss)
            {
                if(enemy.Mutation!=0) EliteMark(enemy,x,y);
                Creature(enemy,x,y,frame,hit);
                return;
            }
            Guardian(game,x,y,frame,hit,enemy.Ascended);
        }

        void HeartAt(int x,int y,int hue)
        {
            var b=At(x,y);
            b.M(0,4.3f).C(-10,-2,-3,-7,0,-3).C(3,-7,10,-2,0,4.3f).F(hue,1);
            b.D(-2,-2,1,.8f,Milk);
            b.M(0,3).Q(3,1,4,-1).Q(4,1,0,3).F(Line,0);
        }
        void GemAt(int x,int y,int hue)
        {
            var b=At(x,y);
            b.M(0,-5).L(4,0).L(0,5).L(-4,0).F(hue,1);
            b.M(0,-4).L(-3,0).L(0,1).F(Paper,0);
            b.M(0,4).L(3,0).L(0,1).F(Mix(hue,Line,90),0);
        }
        void Coin(int x,int y)
        {
            var b=At(x,y);
            b.D(0,0,5,5,0xd17631,1);
            b.D(0,-.75f,4,3.9f,Gold);
            b.Star(0,-.35f,3,0xb95b22);
            b.D(-2,-3,1.2f,.72f,Paper);
        }
        void Bomb(int x,int y)
        {
            var b=At(x,y);
            b.M(0,-4).Q(-1,-8,3,-7).S(Line,1.5f);
            b.Star(3,-7,2.2f,Gold);
            b.D(0,0,5,5,0x4c476a,1);
            b.D(-1,-1,3,3,0x8d89b0);
            b.D(-2,-2,1,1,Milk);
        }

        static readonly V[] OrbitPoints=BuildOrbit();
        static V[] BuildOrbit()
        {
            var points=new V[360];
            for(int i=0;i<points.Length;i++) points[i]=new V(1,0).Turn(i*.0174533f);
            return points;
        }

        void Furniture(Room room,float time)
        {
            for(int i=0;i<room.Containers.Count;i++)
            {
                int x=(int)room.Containers[i].X,y=(int)room.Containers[i].Y;
                bool jar=i%2==0;
                Oval(x,y+6,10,4,Ink,140);
                if(room.BrokenAt(i))
                {
                    for(int j=0;j<4;j++)
                        Box(x-7+4*j,y+2+j%3,3,2,jar?0x5899a8:0x905940);
                }
                else if(jar)
                {
                    var a=At(x,y);
                    a.M(-4,-7).C(-13,2,-5,9,-3,8).L(4,8).C(9,6,10,-1,4,-7).F(0x358fa0,1.55f);
                    a.D(-1,-1,5.6f,5.3f,0x57c7b9);
                    a.Round(-6,-10,12,4,2,0x89e4c6,1.35f);
                    a.M(-7,1).Q(0,4,7,1).S(Gold,1.5f);
                    a.D(-3,-2,1.3f,1.8f,Milk);
                }
                else
                {
                    Block(x-9,y-9,18,18,0xa85c41);
                    var a=At(x,y);
                    for(int s=-1;s<=1;s+=2)
                    {
                        a.M(-6,-6*s).L(6,6*s).S(0x572940,4);
                        a.M(-6,-6*s).L(6,6*s).S(0xffb86c,2);
                    }
                    Inlay(x,y,2,Gold,230);
                }
            }
            if(room.Kind==RoomKind.Observatory)
            {
                // Brass orrery with three eccentric orbits. All markings sit under the actors.
                Oval(240,168,154,68,0x10112c,202);
                for(int band=0;band<3;band++)
                {
                    int c=band==0?0x6ee3ff:band==1?0xcf96ff:0xffc468;
                    int rx=69+band*38,ry=34+band*14;
                    for(int j=0;j<360;j++)
                    {
                        var v=OrbitPoints[j];
                        int x=240+(int)(v.X*rx),y=168+(int)(v.Y*ry);
                        Box(x,y,2,1,c,76);
                        if(j%30==0) Box(x-1,y-1,3,3,c,138);
                    }
                    var p=new V(1,0).Turn(band*2.1f+time*(.34f+band*.13f));
                    int sx=240+(int)(p.X*rx),sy=168+(int)(p.Y*ry);
                    Glow(sx,sy,17,c);
                    Oval(sx,sy,4,4,Ink);
                    Oval(sx,sy,3,3,c);
                    Box(sx-1,sy-1,2,2,0xfff2de);
                }
                for(int i=0;i<8;i++)
                {
                    var ray=new V(1,0).Turn(.785398f*i);
                    for(int j=0;j<(i%2==0?28:16);j++)
                    {
                        int w=1+(28-j)/8;
                        Box(240+(int)(ray.X*j)-w,168+(int)(ray.Y*j),w*2,2,0xffd690,90);
                    }
                }
                Glow(240,168,24,0x88cbff);
                return;
            }
            if(room.Kind!=RoomKind.Spring && room.Kind!=RoomKind.Forge) return;
            bool full=room.Drops.Count>0,water=room.Kind==RoomKind.Spring;
            int hue=water?0x5defff:0xff9138;
            for(int d=-1;d<=1;d+=2)
            {
                int x=240+d*73;
                Oval(x,176,21,7,Ink,168);
                Block(x-13,144,26,33,stone);
                Block(x-15,139,30,9,stone);
                Block(x-17,172,34,9,stone);
                Box(x-9,150,18,20,Ink);
                if(full)
                {
                    Glow(x,159,32,hue);
                    for(int i=0;i<5;i++)
                    {
                        int h=6+(int)(4*Math.Sin(time*6+i));
                        int u=x-7+i*3;
                        if(water) Box(u,149+h,2,16-h,hue);
                        else Box(u,168-h,2,h,hue);
                    }
                }
                Inlay(x,144,4,full?hue:moss,255);
            }
            Oval(240,176,25,7,Ink,198);
            if(water)
            {
                Oval(240,169,22,10,stone);
                Oval(240,166,22,9,0x87a7ac);
                Oval(240,165,19,7,Ink);
                if(full)
                {
                    Oval(240,165,18,6,0x238db2);
                    for(int i=0;i<4;i++)
                        Box(227+i*6,162+(int)(Math.Sin(i+time*4)*3),5,1,0x94faff);
                }
            }
            else
            {
                Block(225,172,30,8,stone);
                Block(232,158,16,15,stone);
                Block(222,153,36,10,full?0xc97d4a:stone);
                Box(221,154,38,2,full?Gold:moss);
                Inlay(240,166,4,full?Gold:moss,200);
            }
        }

        void DrawDrop(Drop drop, float time)
        {
            int x = (int)drop.Pos.X, y = (int)drop.Pos.Y;
            Oval(x,y+5,8,3,Ink,154);
            int bob = (int)(2*Math.Sin(time*4));
            switch (drop.Kind)
            {
                case Loot.Chest:
                    Coffer(x,y,drop.Id);
                    break;
                case Loot.Offer:
                    Glow(x,y,17,drop.Id==5?Red:Gold);
                    Icon(drop.Id switch {0=>37,1=>42,2=>41,3=>43,4=>38,_=>23},false,x,y+bob,2);
                    break;
                case Loot.Water:
                    Glow(x,y-18,26,0x5beaff);
                    Inlay(x,y-20+bob,6,Ink,255);
                    Inlay(x,y-20+bob,5,0x87ffed,255);
                    Box(x-1,y-23+bob,2,4,0xffffff);
                    break;
                case Loot.Ward:
                    Glow(x,y-22,26,0xff873d);
                    var ward=At(x,y-23+bob);
                    ward.M(-7,-7).Q(0,-4,7,-7).Q(8,4,0,8).Q(-8,5,-7,-7).F(0xa64c37,1.8f,Gold);
                    ward.Star(0,0,5,Gold);
                    break;
                case Loot.Coin: Coin(x,y+bob); break;
                case Loot.Heart: HeartAt(x,y+bob,Red); break;
                case Loot.Bomb: Bomb(x,y+bob); break;
                case Loot.Relic:
                    Block(x-8,y,16,9,stone);
                    Block(x-11,y-3,22,6,stone);
                    int hue = Catalog.Items[drop.Id].Color;
                    LampLight(x,y-10,21,hue);
                    Icon(drop.Id,false,x,y-14+bob,2);
                    break;
                case Loot.Charm:
                    int c = Catalog.Charms[drop.Id].Color;
                    Glow(x,y,18,c);
                    Ring(x,y+bob,10,c);
                    Icon(drop.Id,true,x,y+bob);
                    break;
                case Loot.Gate:
                    Glow(x,y,24,Gold);
                    Ring(x,y,13+bob,Gold);
                    GemAt(x,y,Gold);
                    break;
                case Loot.Portal:
                    int tint = drop.Id == 0 ? Mint : 0xcd9aff;
                    Glow(x,y,33,tint);
                    Oval(x,y,18,10,tint);
                    Oval(x,y,16,8,Ink);
                    Oval(x,y,10+bob,4,0x358c8d);
                    Oval(x,y,7+bob,3,Ink);
                    break;
            }
        }
    }
}
