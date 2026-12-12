using System;
using System.Drawing;

namespace DesktopRogue
{
    internal sealed partial class Renderer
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
        static readonly int[] Gems = { 0xff655b, 0x75e2ff, 0xc38aff, 0xff9d43, 0x8bff89, Gold };

        void Sprite(string[] sprite, int x, int y, int a, int b, int c, int scale = 1, bool flash = false)
        {
            x -= sprite[0].Length * scale / 2;
            y -= sprite.Length * scale / 2;
            foreach (string row in sprite)
            {
                for (int i = 0; i < row.Length; i++)
                {
                    char k = row[i];
                    if (k == ' ') continue;
                    int color = k == '#' ? 0x0b0e18 : flash ? 0xffffff :
                        k == 'w' ? 0xfff4df : k == 'a' ? a : k == 'b' ? b :
                        k == 'c' ? c : k == 'e' ? 0x39556d : 0x182033;
                    Box(x+i*scale,y,scale,scale,color);
                }
                y += scale;
            }
        }

        void DrawPlayer(Game game)
        {
            int x = (int)game.Player.X, y = (int)game.Player.Y;
            Oval(x,y+6,10,4,Ink,181);
            int bob = (int)(1.6*Math.Sin(game.Time*(game.Walking ? 20 : 4)));
            y += bob - 4;
            if (game.Invincible > 0 && game.Hp < game.MaxHp && (int)(game.Time*14)%2==0)
                Oval(x,y,13,13,Mint,92);
            int side = game.Aim.X < 0 ? 1 : -1;
            Box(x+side*11-3,y+4,7,3,0xf26531);
            Box(x+side*14-2,y+3+bob,4,2,Gold);
            Sprite(Hood,x,y,0xffad42,0x9cb9c9,0xe45528);
            x += (int)Math.Round(game.Aim.X * 2);
            y += (int)Math.Round(game.Aim.Y * 2);
            Box(x-3,y-1,2,3,Mint);
            Box(x+1,y-1,2,3,Mint);
        }

        void DrawEnemy(Enemy enemy, Game game)
        {
            int x = (int)enemy.Pos.X, y = (int)enemy.Pos.Y;
            bool boss = enemy.Kind == Monster.Keeper;
            int r = enemy.Radius;
            Oval(x,y+r-2,r,4,Ink,177);
            y += (int)(2*Math.Sin(game.Time*5+x)) - 2;
            if (enemy.Windup > 0)
            {
                for (int i = 1; i <= 15; i++)
                {
                    var p = enemy.Pos + enemy.Velocity * (.035f*i);
                    if (p.X > 33 && p.X < 447 && p.Y > 69 && p.Y < 267)
                        Box((int)p.X,(int)p.Y,3,2,Red);
                }
                x += (int)(2*Math.Sin(game.Time*55));
            }
            bool hit = enemy.Flash > 0 || (enemy.Windup > 0 && (int)(game.Time*12)%2 == 0);
            switch (enemy.Kind)
            {
                case Monster.Wisp: Sprite(Wisp,x,y,0xffaa70,Red,0x752b58,1,hit); break;
                case Monster.Eye: Sprite(Eye,x,y,0xe399ff,0x883f93,0xec4268,1,hit); break;
                default:
                    if (boss)
                    {
                        Glow(x,y,34,accent);
                        for (int j = -1; j <= 1; j++) Box(x+j*6-2,y-19+Math.Abs(j)*2,4,8,Gold);
                        Box(x-8,y-13,16,3,Gold);
                        Box(x-2,y-14,4,4,Red);
                    }
                    Sprite(Beetle,x,y,boss ? accent : 0xffc565,boss ? moss : 0xcd532e,
                        boss ? 0x332041 : 0x692446,boss ? 2 : 1,hit);
                    break;
            }
        }

        void Coin(int x,int y)
        {
            Oval(x,y,5,5,Ink);
            Oval(x,y,4,4,0xd78226);
            Oval(x,y-1,4,3,Gold);
            Box(x-1,y-3,2,5,0xae6520);
            Box(x-2,y-3,1,4,0xfff3bb);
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
                    Glow(x,y-10,21,Gems[drop.Id]);
                    Sprite(Gem,x,y-13+bob,Gems[drop.Id],0x6b4766,0,2);
                    break;
                case Loot.Portal:
                    Glow(x,y,33,Mint);
                    Oval(x,y,18,10,Mint);
                    Oval(x,y,16,8,Ink);
                    Oval(x,y,10+bob,4,0x358c8d);
                    Oval(x,y,7+bob,3,Ink);
                    break;
            }
        }
    }
}
