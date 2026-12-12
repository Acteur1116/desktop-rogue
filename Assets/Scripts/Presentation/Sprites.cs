using System;

namespace DesktopRogue
{
    internal sealed partial class PixelScene
    {
        static readonly string[] Hood = {
            "  ##          ##  ",
            " #ww#        #ww# ",
            " #waw#      #waw# ",
            " #wabw######wbaw# ",
            " #wbwwwwwwwwwwbw# ",
            " #wwwwwwwwwwwwww# ",
            "#wwwwwwwwwwwwwwww#",
            "#wwww########wwww#",
            "#www#dddddddd#www#",
            "#bw#dddddddddd#wb#",
            "#bw#dddddddddd#wb#",
            "#bw#dddddddddd#wb#",
            " #bb#dddddddd#bb# ",
            "  #bb########bb#  ",
            "   #aaaaaaaccc#   ",
            "   #cccccccccc#   ",
            "  #wb#eeeeee#bw#  ",
            "  #bb#eeeeee#bb#  ",
            "   ###bbbbbb###   ",
            "    #dd####dd#    ",
            "    ####  ####    "
        };
        static readonly string[] Wisp = {
            "      ##      ",
            "     #w#  #   ",
            "   # #aw##a#  ",
            "  #a#aaaaaa#  ",
            " #aaaaaaaaaa# ",
            "#aaaabbbbaaaa#",
            "#ab##bbbb##ba#",
            "#abb######bba#",
            "#bbcwwccwwcbb#",
            " #bccccccccb# ",
            " #bccbbccbbc# ",
            "  ## #b## ##  ",
            "      #       "
        };
        static readonly string[] Eye = {
            "      ####      ",
            "    ##aaaa##    ",
            "  ##abbbbbba##  ",
            " #ab########ba# ",
            " #b#wwwwwwww#b# ",
            "#b#wwwccccwww#b#",
            "#b#wwc##wwcww#b#",
            "#b#wwc####cww#b#",
            "#b#wwwccccwww#b#",
            " #b#wwwwwwww#b# ",
            " #ab########ba# ",
            "  ##bbbbbbbb##  ",
            "    ##aaaa##    ",
            "      ####      "
        };
        static readonly string[] Beetle = {
            " #            # ",
            "#a#  ######  #a#",
            "#ab##aawwaa##ba#",
            "#ba#aaabbaa#ab# ",
            " #baaaabbaaaab# ",
            " #baabbbbbbaab# ",
            "#cbb##bbbb##bbc#",
            "#cc#ww####ww#cc#",
            " #c#ww####ww#c# ",
            " #bc########cb# ",
            "#ab#bc####cb#ba#",
            " ## #b####b# ## ",
            "     ##  ##     "
        };
        static readonly string[] Heart = {
            " ##  ## ","#ww##aa#","#waaaaa#","#aaaaab#"," #aaab# ","  #ab#  ","   ##   "
        };
        static readonly string[] Gem = {
            "    #    ","   #w#   ","  #wwa#  "," #wwaaa# ","#waaaabb#"," #aaabb# ","  #abb#  ","   #b#   ","    #    "
        };
        static readonly string[] Moth = {
            "  #        #  "," #a#      #a# ","#waa# ## #aaw#","#waab#ww#baaw#",
            " #baa####aab# ","  #bc#ww#cb#  "," #aab#bb#baa# ","#wab#b##b#baw#"," #b# #cc# #b# ","  #   ##   #  "
        };
        static readonly string[] Spore = {
            "     ####     ","   ##aaaa##   ","  #aawwaaab#  "," #aaawwaawwb# ",
            " #abbaaaaaab# ","#abbbaabbbbab#","#bccbbbbbbccb#","  ##wwwwww##  ","  #wb#ww#bw#  ","  #wwwwwwww#  ","   #bbwwbb#   ","    ######    "
        };
        static readonly string[] Totem = {
            " ####  #### ","#wwwa##awww#","#bbbaaaabbb#"," #abbbbbba# "," #b######b# ",
            " #b#acca#b# "," #b#acwa#b# "," #b######b# "," #abbbbbba# ","#abb#bb#bba#","#bbb#bb#bbb#","  ########  "
        };
        static readonly string[] Chime = {
            "       ####       ","      #awba#      ","      #a##b#      ",
            "    ##aaaaab##    ","   #awwaaabbbb#   ","  #awwaaaaaabbb#  ",
            "  #awa######abb#  ","  #aa###cw###bb#  ","  #ab###cc###bb#  ",
            "  #aab######bbb#  ","  #waaaabbbbbbb#  "," #bbbbbbbbbbbbbb# ",
            "#awwwaaaaaaabbbbb#","#aaaaaaaaaaaaaabb#"," ######bbbb###### ",
            "      #aabb#      ","       ####       "
        };
        static readonly string[] Shade = {
            "     ##     ","   ##aa##   ","  #aaabba#  "," #abbbabba# "," #b######b# ","#bb#c##c#bb#",
            "#ba######ab#","#aabbccbbba#"," #aabbbbba# "," #baaaaaab# ","#bb#aa#aaab#"," ## ##  ### "
        };

        void Portrait(Hero hero,int x,int y,int z,V aim,bool animated=false)
        {
            var color = Catalog.Heroes[(int)hero].Color;
            int shade = hero == Hero.Falcon ? 0x468b90 : hero == Hero.Oracle ? 0x7352a0 :
                hero == Hero.Bulwark ? 0x845446 : 0x9cb9c9;
            Sprite(animated?Cowl:Hood,x,animated?y-3:y,color,shade,0x992e42,z);
            void Part(int dx,int dy,int w,int h,int c) => Box(x+dx*z,y+dy*z,w*z,h*z,c);
            switch (hero)
            {
                case Hero.Frost:
                    Part(-7,-9,14,3,shade);
                    for(int i=-1;i<=1;i++) Part(i*5-1,-12+Math.Abs(i)*2,3,6,color);
                    Part(-1,-11,1,4,0xffffff);
                    break;
                case Hero.Weaver:
                    for(int i=-1;i<=1;i+=2)
                    {
                        Part(i*7-3,-10,6,6,color);
                        Part(i*7-1,-9,2,12,Gold);
                    }
                    Part(-5,-7,10,2,shade);
                    for(int d=-1;d<=1;d+=2)
                    {
                        Part(d*7-2,-9,4,3,0x973a70);
                        Part(d*7-1,-9,2,2,0xffe0ba);
                    }
                    break;
                case Hero.Falcon:
                    for (int j=0;j<3;j++)
                    {
                        Part(-12+j,-7+j*2,6,2,j==0 ? Mint : color);
                        Part(6-j,-7+j*2,6,2,j==0 ? Mint : color);
                    }
                    Part(-6,-5,12,2,shade);
                    Part(-3,-7,6,3,0x276476);
                    Part(-1,-8,2,4,Gold);
                    Part(-1,-8,1,2,0xffffff);
                    break;
                case Hero.Bulwark:
                    Part(-8,-9,16,6,shade);
                    Part(-9,-6,18,3,color);
                    Part(-2,-11,4,8,Gold);
                    Part(-10,4,5,5,color);
                    Part(5,4,5,5,color);
                    Part(-6,-8,12,1,0xc07a50);
                    Part(-1,-10,2,6,0xffedbe);
                    for(int d=-1;d<=1;d+=2)
                    {
                        Part(7*d-2,5,4,3,shade);
                        Part(7*d-1,5,2,1,Gold);
                        Part(6*d-1,-5,2,1,Gold);
                    }
                    break;
                case Hero.Oracle:
                    for (int j=0;j<5;j++) Part(-1-j*2,-12+j*2,3+j*3,2,shade);
                    Part(-10,-6,20,2,color);
                    Part(-1,-8,2,4,Gold);
                    Part(-2,-7,4,2,Gold);
                    break;
            }
            int ax = (int)Math.Round(aim.X*2), ay = (int)Math.Round(aim.Y*2);
            int eyes = hero == Hero.Lantern ? Mint : color;
            Part(ax-3,ay-1,2,3,eyes);
            Part(ax+1,ay-1,2,3,eyes);
            Part(ax-3,ay-1,1,1,0xffffff);
            Part(ax+1,ay-1,1,1,0xffffff);
            Part(-3,5,5,1,0xd43b38);
            Part(-1,5,2,2,Gold);
            Part(-1,5,1,1,0xfffddd);
            Part(-3,7,1,2,shade);
            Part(2,7,1,2,0x19203b);
        }

        void Sprite(string[] sprite, int x, int y, int a, int b, int c, int scale = 1, bool flash = false)
        {
            x -= sprite[0].Length * scale / 2;
            y -= sprite.Length * scale / 2;
            for(int j=0;j<sprite.Length;j++)
            {
                string row=sprite[j];
                for (int i = 0; i < row.Length; i++)
                {
                    char k = row[i];
                    if (k == ' ') continue;
                    int color = k == '#' ? 0x0b0e18 : flash ? 0xffffff :
                        k == 'w' ? 0xfff4df : k == 'a' ? a : k == 'b' ? b :
                        k == 'c' ? c : k == 'e' ? 0x39556d : 0x182033;
                    int px=x+i*scale;
                    Box(px,y,scale,scale,color);
                    if(flash || k=='#' || k=='d') continue;
                    // Warm upper-left rim, cool occlusion on the opposite side.
                    bool top=j==0 || i>=sprite[j-1].Length || sprite[j-1][i]!=k;
                    bool edge=i==0 || row[i-1]!=k;
                    if(i*2+j>row.Length+sprite.Length/2)
                        Box(px,y,scale,scale,0x202350,k=='w'?43:63);
                    if(top && i<row.Length*2/3) Box(px,y,scale,1,0xffe6b1,95);
                    if(edge && j<sprite.Length*2/3) Box(px,y,1,scale,0xe9fffc,78);
                    if(k=='w' && j>sprite.Length/4 && (i<4 || i>=row.Length-4))
                        Box(px,y,scale,scale,0x6096be,66);
                }
                y += scale;
            }
        }

        // Keyed pixel poses. The four walking frames replace the hem and boots,
        // keeping the planted foot at ground level when the shoulders lift.
        static readonly string[][] Boots={
            new[]{"  #baaaaaab#  ","  #bbeeebbb#  ","  #ab####ba#  ","  #dd#  #dd#  ","  ####  ####  "},
            new[]{"  #baaaaaab#  ","  #abbeeebb#  "," #waa##bbb#   "," #abb# ###    "," #ddd#        "," #####        "},
            new[]{"  #baaaaaab#  ","   #beeeeb#   ","   #bb#bb#    ","    #d#dd#    ","    ######    "},
            new[]{"  #baaaaaab#  ","  #bbeeebba#  ","   #bbb##aaw# ","    ### #bba# ","        #ddd# ","        ##### "},
            new[]{"  #baaaaaab#  ","   #beeeeb#   ","    #bb#bb#   ","    #dd#d#    ","    ######    "},
            new[]{"  #baaaaaab#  "," #abbeeeebba# "," #bb######bb# ","#ddd#    #ddd#","#####    #####"}
        };
        static readonly string[] Cowl=new ArraySegment<string>(Hood,0,16).ToArray();
        static readonly int[] Cadence={9,13,7,8,10,11};
        internal static float StepPreviewTime(Hero hero,int frame) => (frame+.1f)/Cadence[(int)hero];
        static readonly int[,] Lift={
            {0,-1,0,-1}, {-1,-2,0,-2}, {1,-1,1,-1},
            {0,-1,-2,-1}, {-1,0,-1,0}, {0,-2,0,-1}
        };

        void HeroFrame(Game g,int x,int y,int tick,int side)
        {
            Hero hero=g.Character;
            int hue=g.Stats.Color;
            int phase=tick%4;
            bool cast=g.Recoil>0;
            int pose=cast?5:g.Walking?phase+1:0;
            int rise=cast?1:g.Walking?Lift[(int)hero,phase]:phase==2?-1:0;
            int wave=phase==1?-1:phase==3?1:0;
            int head=y-4+rise;
            int reach=cast?3:0;
            // Thread tails and wings lie behind the body.
            for(int i=0;i<10;i++)
            {
                int dy=i<4?0:((phase+i/3)%4==0?1:(phase+i/3)%4==2?-1:0);
                int py=head+5+dy*(g.Walking?2:1);
                int px=x+side*(5+i);
                Box(px,py-1,2,4,Ink);
                Box(px,py,2,2,i>7?Gold:hue);
            }
            if(hero==Hero.Weaver)
                for(int d=-1;d<=1;d+=2)
                for(int j=0;j<7;j++)
                {
                    int u=x+d*(9+j),v=head-3+j+wave*(j/3);
                    Box(u,v,1,4,Ink);
                    Box(u,v+1,1,2,j%3==0?Gold:hue);
                }

            Sprite(Boots[pose],x,y+5,hue,0x465276,Gold);
            Portrait(hero,x,head,1,g.Aim,true);
            int hand=x-side*(9+reach),grip=head+4+wave;
            switch(hero)
            {
                case Hero.Lantern:
                    int lamp=grip+(g.Walking?wave:0);
                    Box(hand-3,lamp-4,7,9,Ink);
                    Box(hand-2,lamp-3,5,7,0x9e4b2e);
                    Box(hand-1,lamp-2,3,5,0xffaa3e);
                    Box(hand,lamp-1+wave,1,3,0xffffd5);
                    Box(hand-3,lamp-3,7,1,Gold);
                    Box(hand-2,lamp+3,5,1,Gold);
                    Glow(hand,lamp,cast?12:7,Gold);
                    break;
                case Hero.Falcon:
                    for(int d=-1;d<=1;d+=2)
                    for(int j=0;j<3;j++)
                    {
                        int u=x+d*(12-j+reach),v=head-6+2*j+wave*(3-j);
                        Box(u-2,v,5,3,Ink);
                        Box(u-2,v,5,2,j==0?Mint:hue);
                        Box(u+d*2,v,1,1,0xfff9d6);
                    }
                    break;
                case Hero.Bulwark:
                    Block(hand-4,grip-5,9,11,hue);
                    Box(hand-2,grip-4,5,9,0x723d40);
                    Inlay(hand,grip,3,Gold,255);
                    Inlay(hand,grip,1,cast?0xffffff:Red,255);
                    break;
                case Hero.Oracle:
                    int orb=head-1+wave*2;
                    Glow(hand,orb,10,hue);
                    Inlay(hand,orb,5,Ink,255);
                    Inlay(hand,orb,4,hue,255);
                    Box(hand-2,orb,5,1,Gold);
                    Box(hand+wave,orb-2,1,5,0xffffff);
                    break;
                case Hero.Frost:
                    for(int j=-1;j<=1;j++)
                    {
                        int u=x+j*5,v=head-11+Math.Abs(j)*2+(j==wave?-2:0);
                        Inlay(u,v,2,hue,255);
                        Box(u,v-2,1,3,0xffffff);
                    }
                    Inlay(hand,grip,3,hue,255);
                    Box(hand,grip-4,1,8,0xeeffff);
                    break;
                case Hero.Weaver:
                    for(int d=-1;d<=1;d+=2)
                    {
                        int u=x+d*(10+reach),v=head+5+wave*d*2;
                        Box(u-1,v-3,3,7,Ink);
                        Box(u,v-3,1,7,Gold);
                        Box(u-2,v,5,1,0xfff7da);
                    }
                    break;
            }
        }

        void DrawPlayer(Game game)
        {
            int x = (int)game.Player.X, y = (int)game.Player.Y;
            Glow(x,y,29,0xffb651);
            Oval(x+3,y+7,13,5,Ink,83);
            Oval(x,y+6,10,4,Ink,181);
            int trim=game.Stats.Color;
            x-=(int)Math.Round(game.Facing.X*game.Recoil*2);
            y-=(int)Math.Round(game.Facing.Y*game.Recoil*2);
            int side=game.Aim.X<0?1:-1;
            if(game.Invincible>0 && !game.Intro && (Calm || (int)(game.Time*14)%2==0))
                Oval(x,y-4,13,13,Mint,92);
            if(game.Ready)
                for(int i=0;i<4;i++)
                {
                    V star=new V(16,0).Turn(game.Time*2+i*1.5708f);
                    Box(x+(int)star.X-1,y+(int)star.Y-1,3,3,Gold);
                }
            int frame=(int)(game.Time*(game.Walking?Cadence[(int)game.Character]:4));
            HeroFrame(game,x,y,frame,side);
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
            y += (int)(2*Math.Sin(game.Time*5+x)) - 2;
            if(!boss && enemy.Hp<enemy.MaxHp)
            {
                Box(x-8,y-16,16,3,Ink);
                Box(x-7,y-15,Math.Max(1,14*enemy.Hp/enemy.MaxHp),1,Red);
            }
            if(boss && enemy.Ascended)
                for(int k=0;k<8;k++)
                {
                    V ray=new V(24,0).Turn(game.Time*1.2f+k*.7854f);
                    Box(x+(int)ray.X-2,y+(int)ray.Y-2,4,4,accent);
                    Box(x+(int)ray.X-1,y+(int)ray.Y-1,2,2,Gold);
                }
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
            switch (enemy.Kind)
            {
                case Monster.Dancer:
                    int wing=(int)(3*Math.Sin(game.Time*14));
                    for(int side=-1;side<=1;side+=2)
                    {
                        Oval(x+side*7,y-3+wing,6,5,Ink);
                        Oval(x+side*7,y-3+wing,5,4,0x7743a0);
                        Box(x+side*10-1,y-7+wing,3,3,0xffe4db);
                        Oval(x+side*8,y-4+wing,3,2,0xff9ed6);
                    }
                    Sprite(Wisp,x,y,0xff9ed6,0xcb5090,0x664280,1,hit);
                    break;
                case Monster.Chime:
                    if(enemy.Cooldown<.48f) Ring(x,y,10+(int)(enemy.Cooldown*20),Gold);
                    Sprite(Chime,x,y,Gold,0x975036,Red,1,hit);
                    break;
                case Monster.Wisp: Sprite(Wisp,x,y,0xffaa70,Red,0x752b58,1,hit); break;
                case Monster.Eye: Sprite(Eye,x,y,0xe399ff,0x883f93,0xec4268,1,hit); break;
                case Monster.Moth: Sprite(Moth,x,y,0x64ebd2,0x287291,0x69557e,1,hit); break;
                case Monster.Spore: Sprite(Spore,x,y,0xf69065,0xbc455b,0x661e4c,1,hit); break;
                case Monster.Totem: Sprite(Totem,x,y,0xf1bc61,0x7f5664,Red,1,hit); break;
                case Monster.Shade: Sprite(Shade,x,y,0xa492ff,0x664cb0,Red,1,hit); break;
                case Monster.Keeper when game.Location==Region.Spire || game.Location==Region.Abyss:
                    FinalKeeper(x,y,game.Location==Region.Spire,hit,game.Time);
                    break;
                default:
                    if (boss)
                    {
                        Glow(x,y,34,accent);
                        for (int j = -1; j <= 1; j++) Box(x+j*6-2,y-19+Math.Abs(j)*2,4,8,Gold);
                        Box(x-8,y-13,16,3,Gold);
                        Box(x-2,y-14,4,4,Red);
                    }
                    var shape = !boss ? Beetle : game.Location switch {
                        Region.Canal or Region.Rift => Eye,
                        Region.Grotto => Moth, Region.Garden => Spore,
                        Region.Crypt => Shade,
                        _ => Beetle
                    };
                    Sprite(shape,x,y,boss ? accent : 0xffc565,boss ? moss : 0xcd532e,
                        boss ? 0x332041 : 0x692446,boss ? 2 : 1,hit);
                    break;
            }
        }

        static readonly string[] Judge={
            "      a      ",
            "  a  awa  a  ",
            "  waawwwaaw  ",
            "  #baaaaab#  ",
            " #wwwwwwwww# ",
            " #waaaaaaaw# ",
            " #ab#####ba# ",
            " #b##wcw##b# ",
            "  #bbwcwbb#  ",
            " #wa#####aw# ",
            "#wwbaawaabww#",
            " #wbbawabbw# ",
            "  #baawaab#  ",
            "    #bab#    ",
            "      a      "
        };
        static readonly string[] NightKing={
            " a         a ",
            " aa       aa ",
            "  aa  c  aa  ",
            "   aaaaaaa   ",
            "  ##bbbbb##  ",
            " #baaaaaaab# ",
            " #ab#####ba# ",
            " #b#cc#cc#b# ",
            "  #d#####d#  ",
            " #abdddddba# ",
            "#abbbbcbbbba#",
            "#bbddcacddbb#",
            " #dddbcbddd# ",
            " #d##bbb##d# ",
            " #   #b#   # "
        };

        void FinalKeeper(int x,int y,bool sun,bool hit,float time)
        {
            Glow(x,y-3,35,sun?Gold:0x974dc8);
            if(sun)
            {
                Ring(x,y-5,18,Gold);
                for(int i=0;i<12;i++)
                {
                    V v=new V(22,0).Turn(i*.523599f);
                    Box(x+(int)v.X-1,y-6+(int)v.Y,3,3,0xfff6bc);
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                int lift=Calm?0:(int)(2*Math.Sin(time*4));
                if(sun)
                {
                    for(int j=0;j<4;j++)
                    for(int k=0;k<10-j;k++)
                    {
                        int px=x+side*(9+2*k),py=y+j*4-k-5+lift;
                        Box(px-1,py,3,4,0xde893d);
                        Box(px-1,py,3,2,0xfff5c8);
                    }
                }
                else
                {
                    for(int k=0;k<19;k++)
                    {
                        int edge=9+k/2+(k>13?lift:0);
                        Box(x+(side<0?-edge:0),y+k-3,edge,1,0x221632);
                        Box(x+side*edge-1,y+k-3,2,1,0xa962da);
                    }
                    for(int k=0;k<4;k++)
                        Box(x+side*(5+4*k)-1,y+15,3,2+(k*3)%5,0x39234e);
                }
            }
            if(sun) Sprite(Judge,x,y,Gold,0xa65538,Red,2,hit);
            else Sprite(NightKing,x,y,0xc6a8ff,0x603c87,0xff759e,2,hit);
        }

        void Coin(int x,int y)
        {
            Oval(x,y,5,5,Ink);
            Oval(x,y,4,4,0xd78226);
            Oval(x,y-1,4,3,Gold);
            Box(x-1,y-3,2,5,0xae6520);
            Box(x-2,y-3,1,4,0xfff3bb);
            Box(x-3,y-3,2,1,0xffffff);
            Box(x+1,y+2,2,1,0xfff1ab);
        }

        void Bomb(int x,int y)
        {
            Box(x,y-6,2,3,0xad8158);
            Box(x+2,y-7,2,2,Gold);
            Oval(x,y,5,5,Ink);
            Oval(x,y,4,4,0x778aa3);
            Oval(x,y+1,3,3,0x344056);
            Box(x-2,y-3,2,2,0xe8fbff);
        }

        void DrawDrop(Drop drop, float time)
        {
            int x = (int)drop.Pos.X, y = (int)drop.Pos.Y;
            Oval(x,y+5,8,3,Ink,154);
            int bob = (int)(2*Math.Sin(time*4));
            switch (drop.Kind)
            {
                case Loot.Coin: Coin(x,y+bob); break;
                case Loot.Heart: Sprite(Heart,x,y+bob,Red,0x992649,0); break;
                case Loot.Bomb: Bomb(x,y+bob); break;
                case Loot.Relic:
                    Block(x-8,y,16,9,stone);
                    Block(x-11,y-3,22,6,stone);
                    int hue = Catalog.Items[drop.Id].Color;
                    LampLight(x,y-10,21,hue);
                    Sprite(Gem,x,y-13+bob,hue,0x6b4766,0,2);
                    break;
                case Loot.Charm:
                    int c = Catalog.Charms[drop.Id].Color;
                    Glow(x,y,18,c);
                    Ring(x,y+bob,10,c);
                    Sprite(Gem,x,y+bob,c,0x694b61,0);
                    break;
                case Loot.Gate:
                    Glow(x,y,24,Gold);
                    Ring(x,y,13+bob,Gold);
                    Sprite(Gem,x,y,Gold,0xd47736,0);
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
