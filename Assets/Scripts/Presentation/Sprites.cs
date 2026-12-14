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

        // Each mask is aligned at the collar. Boots are shared with the walk cycle.
        static readonly string[] FalconMask={
            "           ##         ",
            "        ###wa#        ",
            "     ###waaa#         ",
            "   ##waaaaabb###      ",
            "  #waaaawaaaaabb#     ",
            "  #aaawwwwwaaabb#     ",
            "##baawwaaaawwaaab###  ",
            "#waabbaaagaaabbaaaaw# ",
            " #waaabgggggbbaaaaw#  ",
            "  #ba##ddgdd##aabb#   ",
            "   ##dddddddddd##     ",
            "   #bddddddddddb#     ",
            "   #abdddggdddbb#     ",
            "    #abdggggdbb#      ",
            "    #aaabggbaa#       ",
            "   #abbbaaaaabb#      "
        };
        static readonly string[] IronMask={
            "        ####        ",
            "       #gaag#       ",
            "      #gaaaag#      ",
            "    ###gbbbbg###    ",
            "   #wwgggaagggbb#   ",
            "  #waaaagwwgaaaab#  ",
            "  #aaabegwwgebbab#  ",
            " #gbbbbeggggebbbbg# ",
            " #gggggggaaggggggg# ",
            " #ab##dddddddd##ba# ",
            " #bb#dddddddddd#bb# ",
            " #eb#dddddddddd#be# ",
            " #gbbb##dddd##bbbg# ",
            "##abbgggeeeegggbba##",
            "#gaab#bebbbbe#baabg#",
            "#bbbe#gggaaggg#ebbb#"
        };
        static readonly string[] OracleMask={
            "             ###      ",
            "            #ga#      ",
            "         ###ab#       ",
            "        #aabb#        ",
            "       #aaabb#        ",
            "      #aaaagbb#       ",
            "     #aawagwgbb#      ",
            "    #aabbggggbbb#     ",
            "   #ggggggwaggggg#    ",
            " ##aaabbbbbbbbaaaa##  ",
            "#aabbb########bbbaab# ",
            " ##b#dddddddddd#bb##  ",
            "   #bddddddddddbb#    ",
            "   #abdddddddddbb#    ",
            "   #bbdddddddddbb#    ",
            "  #aabbb####bbbbaa#   ",
            " #ab#gggaaagggg#bba#  ",
            "  ## #bbbgwgbbb# ##   "
        };
        static readonly string[] IceMask={
            "         ##         ",
            "     #  #ww#  #     ",
            "    #w# #wa# #w#    ",
            "  # #a##waaa##a# #  ",
            " #w##awwwaawwwa##w# ",
            " #aaawwaaaaaawwaaa# ",
            " #bawwaabwwbaawwaa# ",
            "  #wwaabbwwbbaaww#  ",
            "  #waabbbggbbbaaw#  ",
            "  #wab##dddd##baw#  ",
            " #aab#dddddddd#baa# ",
            " #abbddddddddddbaa# ",
            " #aabddddddddddbaa# ",
            " #wabbb######bbbaa# ",
            "#wa##wwaaawwaaww##a#",
            "##  #bbaaawwaabb# ##"
        };
        static readonly string[] LoomMask={
            "   ###          ###   ",
            "  #wag#        #gaw#  ",
            " #aaab#  ####  #baaa# ",
            " #abbag##waaa##gabbba#",
            "#baaagaaawwaaabaagbaa#",
            "#agaaggabbbbbbaaggaag#",
            " #gggbbbaaaabbbbbggg# ",
            "  #gaabbbwwbbbbaag#   ",
            "  #bab##bgwgb##bab#   ",
            " #gaa#dddddddddd#aag# ",
            " #baa#dddddddddd#aab# ",
            " #gaa#dddddddddd#aag# ",
            "  #bbabddddddddbabb#  ",
            "  #gaab########baag#  ",
            "  #ab#agggwwggga#ba#  ",
            "  #g# #abbggbba# #g#  "
        };

        void Portrait(Hero hero,int x,int y,int z,V aim,bool animated=false)
        {
            int hue=Catalog.Heroes[(int)hero].Color;
            var (mask,shade)=hero switch {
                Hero.Falcon=>(FalconMask,0x226577), Hero.Bulwark=>(IronMask,0x804051),
                Hero.Oracle=>(OracleMask,0x523881), Hero.Frost=>(IceMask,0x3362a2),
                Hero.Weaver=>(LoomMask,0x852e62), _=>(Cowl,0x9cb9c9)
            };
            if(!animated) Sprite(Boots[0],x,y+9*z,hue,shade,Gold,z);
            Sprite(mask,x,y+(5-mask.Length/2)*z,hue,shade,0xad383c,z);
            void Part(int dx,int dy,int w,int h,int c) => Box(x+dx*z,y+dy*z,w*z,h*z,c);
            int ax=(int)Math.Round(aim.X*1.5),ay=(int)Math.Round(aim.Y);
            int eyes=hero==Hero.Lantern?Mint:hue;
            for(int i=-1;i<=1;i+=2)
            {
                int u=ax+(i<0?-3:1);
                Part(u,ay-1,2,hero==Hero.Bulwark?2:3,eyes);
                Part(u,ay-1,1,1,0xffffff);
            }
            Part(-1,4,2,2,Gold);
            Part(-1,4,1,1,0xfffddd);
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
                        k == 'g' ? Gold : k == 'w' ? 0xfff4df : k == 'a' ? a : k == 'b' ? b :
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
            V look=g.Look.Squared>0?g.Look:g.Aim;
            int dx=Math.Sign(look.X),dy=Math.Sign(look.Y);
            int head=y-4+rise+dy;
            if(g.Flinch>.13f) { head+=2; pose=0; }
            int reach=cast?3:0;
            // Thread tails and wings lie behind the body.
            for(int i=0;i<10;i++)
            {
                int flutter=i<4?0:((phase+i/3)%4==0?1:(phase+i/3)%4==2?-1:0);
                int py=head+5+flutter*(g.Walking?2:1)-(int)(look.Y*i*.7f);
                int px=x+side*(5+(int)(i*(1-.45f*Math.Abs(look.Y))));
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
            Portrait(hero,x+dx,head,1,look,true);
            if(dy<0)
            {
                // Keep the hero's unique outline visible around the back of the hood.
                Oval(x+dx,head,6,4,Ink);
                Oval(x+dx,head-1,5,3,0x36324e);
                Box(x+dx-3,head-3,6,1,hue);
                Box(x+dx-1,head-2,2,4,hue);
                if(dx!=0) Box(x+dx*6,head-1,2,2,0xfff4ca);
            }
            int hand=x+(dx==0?6:dx*(dy==0?10:8))+dx*reach;
            int grip=head+4+wave+dy*(dx==0?6:5);
            if(hero!=Hero.Falcon && hero!=Hero.Weaver)
            {
                int shoulder=x+(dx<0?-4:4);
                for(int j=0;j<=7;j++)
                {
                    int u=shoulder+(hand-shoulder)*j/7;
                    int v=head+4+(grip-head-4)*j/7;
                    Box(u-2,v-1,4,4,Ink);
                    Box(u-1,v,2,2,j>5?Gold:hue);
                }
            }
            if(dy!=0)
            {
                int u=x+dx*5;
                Box(u-2,head+dy*5,5,3,Ink);
                Box(u-1,head+dy*5,3,2,hue);
            }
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
                        int u=x+d*(12-j+reach),v=head-6+2*j+wave*(3-j)+dy*4+dx*d*2;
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
                    int orb=grip-3+wave;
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
                        int u=x+d*(10+reach),v=head+5+wave*d*2+dy*4+dx*d*3;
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
                    Box(x+(int)star.X-1,y+(int)star.Y-1,3,3,Gold);
                }
            int frame=(int)(game.Time*(game.Walking?Cadence[(int)game.Character]:4));
            HeroFrame(game,x,y,frame,side);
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

        // Discrete silhouettes, timed by the simulation. A freeze also stops the animation.
        static readonly int[] WingHeight={-5,-2,2,-1}, StepOffset={-2,0,2,1};
        void Creature(Enemy e,int x,int y,int frame,bool flash)
        {
            int stride=StepOffset[frame],wing=WingHeight[frame];
            int light=flash?0xffffff:Gold;
            switch(e.Kind)
            {
                case Monster.Beetle:
                    for(int d=-1;d<=1;d+=2)
                    for(int k=0;k<3;k++)
                    {
                        int v=y+k*4-4+(k==1?-stride:stride)*d;
                        Box(x+d*8-2,v,5,2,Ink);
                        Box(x+d*9-1,v+1,2,2,0xd57644);
                    }
                    Sprite(Beetle,x,y,0xffc565,0xcd532e,0x692446,1,flash);
                    break;
                case Monster.Dancer:
                case Monster.Moth:
                    bool pink=e.Kind==Monster.Dancer;
                    for(int d=-1;d<=1;d+=2)
                    {
                        int u=x+d*(8-frame%2),v=y+wing;
                        int color=pink?0xff9ed6:0x64ebd2;
                        int baseColor=pink?0x773f97:0x256487;
                        Oval(u,v,6,frame==2?3:5,Ink);
                        Oval(u,v,5,frame==2?2:4,baseColor);
                        Inlay(u+d,v-1,2,flash?0xffffff:color,255);
                        Box(u+d*3,v-2,1,2,0xfff1cd);
                        Oval(u-d*2,y+4-wing/2,4,3,Ink);
                        Oval(u-d*2,y+4-wing/2,3,2,color);
                    }
                    if(pink) Sprite(Wisp,x,y,0xff9ed6,0xcb5090,0x664280,1,flash);
                    else Sprite(Moth,x,y,0x64ebd2,0x287291,0x69557e,1,flash);
                    break;
                case Monster.Chime:
                    if(e.Cooldown<.48f) Ring(x,y,10+(int)(e.Cooldown*20),Gold);
                    Sprite(Chime,x,y,Gold,0x975036,Red,1,flash);
                    Box(x-3,y+7,6,2,Ink);
                    Oval(x+stride,y+8,2,2,light);
                    Box(x+stride-1,y+6,2,1,0xffffff);
                    break;
                case Monster.Wisp:
                    for(int j=0;j<3;j++)
                    {
                        int h=3+(frame+j)%4;
                        Box(x+j*4-5+stride,y-4-h,2,h,0xf8654b);
                        Box(x+j*4-5+stride,y-3-h,1,h-1,light);
                    }
                    Sprite(Wisp,x,y,0xffaa70,Red,0x752b58,1,flash);
                    break;
                case Monster.Eye:
                    Sprite(Eye,x,y,0xe399ff,0x883f93,0xec4268,1,flash);
                    if(frame==3 && !flash)
                    {
                        Box(x-6,y-3,12,6,0x883f93);
                        Box(x-6,y,12,1,Ink);
                    }
                    else
                    {
                        Oval(x,y,5,3,0xfff4df);
                        Oval(x+stride,y,3,3,Red);
                        Oval(x+stride,y,2,2,Ink);
                        Box(x+stride-1,y-2,2,2,0xffffff);
                    }
                    break;
                case Monster.Spore:
                    for(int d=-1;d<=1;d+=2)
                    {
                        int u=x+d*(5+frame%2),v=y+5+d*stride;
                        Box(u-2,v,5,3,Ink);
                        Box(u-1,v,3,2,0xffdbaa);
                    }
                    Sprite(Spore,x,y,0xf69065,0xbc455b,0x661e4c,1,flash);
                    Box(x+stride-1,y-8-frame,2,2,0xffbd75,205);
                    break;
                case Monster.Totem:
                    Sprite(Totem,x,y,0xf1bc61,0x7f5664,Red,1,flash);
                    for(int i=0;i<3;i++)
                    {
                        var p=new V(10,0).Turn(i*2.0944f+frame*.5236f);
                        Inlay(x+(int)p.X,y+(int)p.Y,2,Ink,255);
                        Inlay(x+(int)p.X,y+(int)p.Y,1,light,255);
                    }
                    break;
                case Monster.Shade:
                    Sprite(Shade,x,y,0xa492ff,0x664cb0,Red,1,flash);
                    for(int k=-1;k<=1;k++)
                    {
                        int u=x+k*4,v=y+3;
                        int length=3+(frame+k+1)%4;
                        for(int j=0;j<length;j++) Box(u-1+j*stride/3,v+j,3,1,0x9978ee,200-j*22);
                    }
                    break;
            }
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
            if(game.Here.Kind==RoomKind.Sentinel)
            {
                SentinelArt(game.Floor,x,y,frame,hit,enemy.Ascended);
                return;
            }
            if(game.Here.Kind==RoomKind.Eclipse)
            {
                EclipseSprite(x,y,frame,hit,enemy.Ascended);
                return;
            }
            Guardian(game.Location,x,y,frame,hit,game.Time);
        }

        // Six discrete steps open each crest during the keeper's grace period.
        void Awaken(Region area,int x,int y,float elapsed)
        {
            int step=Math.Min(6,(int)(elapsed*7));
            int beat=StepOffset[(int)(elapsed*7)%4];
            int trim=area==Region.Spire?0xffefb4:area==Region.Abyss?0xd684ff:Gold;
            if(!Calm && elapsed<.55f)
            {
                int r=17+(int)(elapsed*62);
                for(int i=0;i<16;i++)
                {
                    V p=new V(r,0).Turn(i*.392699f+elapsed);
                    Box(x+(int)p.X-1,y+(int)p.Y-1,3,3,trim,200-(int)(elapsed*350));
                }
            }
            int style=(int)area%3;
            for(int sign=-1;sign<=1;sign+=2)
            {
                for(int i=0;i<3;i++)
                {
                    int reach=13+step*2+(2-i)*3;
                    int px=x+sign*reach,py=y-14+i*12+beat*(i+1);
                    if(style==0) // Layered antlers, furnace fins, rift blades.
                    {
                        for(int k=0;k<step+3;k++)
                        {
                            int u=px-sign*k*2,v=py+k;
                            Box(u-2,v-5,5,11,Ink);
                            Box(u-1,v-3,3,7,accent);
                            Box(u-1,v-3,3,2,trim);
                        }
                    }
                    else if(style==1) // Suspended crystals.
                    {
                        int h=4+step-i;
                        for(int k=-h;k<=h;k++)
                        {
                            int w=(h-Math.Abs(k))/2;
                            Box(px-w-1,py+k,2*w+3,1,Ink);
                            Box(px-w,py+k,2*w+1,1,accent);
                            if(w>0) Box(px-w,py+k,w,1,trim);
                        }
                    }
                    else // Constellations orbit the mask.
                    {
                        V v=new V(10+step*3,0).Turn(elapsed*1.7f+i*1.0472f)*sign;
                        px=x+(int)v.X;
                        py=y+(int)v.Y;
                        Oval(px,py,6,6,Ink);
                        Oval(px,py,4,4,accent);
                        Box(px-1,py-3,2,6,trim);
                        Box(px-3,py-1,6,2,trim);
                    }
                }
            }
            for(int i=-2;i<=2;i++)
            {
                int h=step*2-Math.Abs(i)*2+beat+2;
                if(h<2) continue;
                int u=x+i*5,v=y-15-h;
                Box(u-2,v,5,h+4,Ink);
                Box(u-1,v+1,3,h+2,accent);
                Box(u-1,v+1,3,3,trim);
            }
        }

        void Guardian(Region region,int x,int y,int frame,bool hit,float time)
        {
            int shift=StepOffset[frame],pulse=WingHeight[frame];
            int paint=hit?0xffffff:accent,trim=hit?0xffffff:Gold;
            if(region==Region.Spire || region==Region.Abyss)
            {
                FinalKeeper(x,y,region==Region.Spire,hit,time);
                return;
            }
            Glow(x,y,33,accent);
            void EyeStone(int u,int v,int radius)
            {
                Oval(u,v,radius+2,radius+1,Ink);
                Oval(u,v,radius,radius-1,0xffead2);
                Oval(u+shift/2,v,radius-2,radius-1,Red);
                Box(u+shift/2-1,v-radius+1,3,2*radius-2,Ink);
                Box(u-2,v-3,3,2,0xffffff);
            }
            switch(region)
            {
                case Region.Cellar:
                    // Root antlers, lacquered bark and a lantern heart.
                    for(int d=-1;d<=1;d+=2)
                    {
                        for(int j=0;j<14;j++)
                        {
                            int u=x+d*(10+j/2),v=y-7-j+shift;
                            Box(u-3,v,6,3,Ink);
                            Box(u-2,v,4,2,0xb66c48);
                            if(j%5==0) Inlay(u+d*3,v,3,paint,255);
                        }
                        Block(x+12*d-6,y-3+d*shift,12,16,moss);
                    }
                    Oval(x,y,15,16,Ink);
                    Oval(x,y-1,13,14,hit?paint:0x77473b);
                    for(int j=-2;j<=2;j++)
                        Box(x+j*5-1,y-9,2,19,0xe69854,126);
                    for(int j=-2;j<=2;j++)
                        Inlay(x+j*6,y-12+Math.Abs(j)*2,6,j%2==0?paint:moss,255);
                    Inlay(x,y+6,6,Ink,255);
                    Inlay(x,y+6,4,trim,255);
                    break;
                case Region.Grotto:
                    for(int d=-1;d<=1;d+=2)
                    for(int i=0;i<4;i++)
                    {
                        int u=x+d*(15+i%2*4),v=y-10+i*7+shift*d;
                        Box(x+(d<0?-18:6),v,12,3,Ink);
                        Box(u-2,v-4,4,9,moss);
                        Inlay(u,v-4,4,paint,255);
                        Box(u-1,v-6,2,3,0xffffff);
                    }
                    Inlay(x,y-4,16,Ink,255);
                    Inlay(x,y-4,14,moss,255);
                    Inlay(x,y-6,10,paint,255);
                    Inlay(x,y-10,4,0xffffff,210);
                    Oval(x,y+5,11,9,Ink);
                    for(int i=-1;i<=1;i++) Oval(x+i*6,y+4,2,3,trim);
                    return;
                case Region.Canal:
                    for(int i=0;i<8;i++)
                    {
                        var p=new V(18,0).Turn(i*.785398f+shift*.05f);
                        int u=x+(int)p.X,v=y+(int)p.Y;
                        Inlay(u,v,6,Ink,255);
                        Inlay(u,v,4,paint,255);
                    }
                    Oval(x,y,18,18,Ink);
                    Ring(x,y,15,paint);
                    EyeStone(x,y,11);
                    return;
                case Region.Foundry:
                    for(int d=-1;d<=1;d+=2)
                    {
                        int u=x+d*15,v=y+shift*d;
                        Block(u-7,v-7,14,18,0x9a4937);
                        for(int j=0;j<3;j++) Box(u-4,v+j*4-4,8,2,paint);
                        Block(x+d*10-3,y-18,7,15,stone);
                        Box(x+d*10-2,y-20+pulse,5,6-pulse,paint);
                    }
                    Block(x-13,y-12,26,27,stone);
                    Block(x-10,y+3,20,11,Ink);
                    for(int i=-2;i<=2;i++) Box(x+i*3-1,y+5,2,6,i%2==0?trim:paint);
                    Box(x-11,y-10,22,3,trim);
                    break;
                case Region.Crypt:
                    for(int d=-1;d<=1;d+=2)
                    {
                        Block(x+d*16-5,y-8+shift*d,10,17,stone);
                        Inlay(x+d*16,y+shift*d,4,trim,255);
                    }
                    Ring(x,y-4,18,trim);
                    for(int j=0;j<20;j++)
                    {
                        int w=7+j/3;
                        Box(x-w,y-3+j,2*w,1,Ink);
                        Box(x-w+2,y-3+j,2*w-4,1,moss);
                    }
                    Oval(x,y-4,13,12,Ink);
                    Oval(x,y-5,11,10,hit?paint:0xe1c596);
                    Box(x-7,y,14,6,0xe1c596);
                    for(int i=-1;i<=1;i++) Box(x+i*4-1,y+3,2,4,Ink);
                    Inlay(x,y-11,4,paint,255);
                    Inlay(x,y+12,4,trim,255);
                    break;
                case Region.Garden:
                    for(int j=0;j<8;j++)
                    {
                        var p=new V(15+shift,0).Turn(j*.785398f);
                        int u=x+(int)p.X,v=y+(int)p.Y;
                        Inlay(u,v,9,Ink,255);
                        Inlay(u,v,7,j%2==0?paint:moss,255);
                        Inlay(u-1,v-1,3,0xffffb5,150);
                    }
                    Oval(x,y,13,13,Ink);
                    Oval(x,y,10,10,0xa0345a);
                    for(int i=-2;i<=2;i++) Box(x+i*3,y+4,2,4-Math.Abs(i),0xffe9c5);
                    break;
                case Region.Rift:
                    for(int j=0;j<9;j++)
                    {
                        var p=new V(19,0).Turn(j*.698132f+shift*.08f);
                        int u=x+(int)p.X,v=y+(int)p.Y;
                        Inlay(u,v,5,moss,255);
                        Inlay(u,v,3,paint,255);
                    }
                    Oval(x,y,17,17,Ink);
                    Oval(x-2,y-3,14,13,paint);
                    Oval(x+3,y-6,14,13,Ink);
                    EyeStone(x+3,y-3,7);
                    return;
            }
            for(int d=-1;d<=1;d+=2)
            {
                int u=x+d*5;
                Oval(u,y-2,5,4,Ink);
                Box(u-2,y-3,4,3,trim);
                Box(u-1,y-3,1,2,0xffffff);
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
                    Oval(x,y,8,9,Ink);
                    Oval(x,y,7,8,0x296580);
                    Oval(x-1,y-2,6,5,0x48afa8);
                    Box(x-5,y-10,10,5,Ink);
                    Box(x-4,y-9,8,2,0x85e9cd);
                    Box(x-3,y-8,6,2,0x295879);
                    Box(x-6,y,12,2,Gold);
                    Box(x-4,y-4,2,3,0xe2fff5);
                }
                else
                {
                    Block(x-9,y-9,18,18,0x995233);
                    for(int j=-6;j<=6;j++)
                    {
                        Box(x+j,y+j-1,1,3,0x502838);
                        Box(x+j,y+j-1,1,1,0xffbd74);
                        Box(x+j,y-j-1,1,3,0xc67843);
                        Box(x+j,y-j-1,1,1,0xffd58a);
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
                    for(int j=0;j<14;j++)
                    {
                        int w=Math.Min(7,14-j);
                        Box(x-w-1,y-30+j+bob,w*2+2,1,Ink);
                        Box(x-w,y-30+j+bob,w*2,1,Gold);
                        Box(x-w+2,y-30+j+bob,w*2-4,1,0xa64c37);
                    }
                    Inlay(x,y-24+bob,3,Gold,255);
                    break;
                case Loot.Coin: Coin(x,y+bob); break;
                case Loot.Heart: Sprite(Heart,x,y+bob,Red,0x992649,0); break;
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
