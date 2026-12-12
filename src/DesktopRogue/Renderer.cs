using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;

namespace DesktopRogue
{
    internal sealed partial class Renderer
    {
        public void Draw(Graphics output, Size size, Game game)
        {
            if (cached != game.Here) BuildArena(game);
            using (g = Graphics.FromImage(scene))
            {
                g.DrawImageUnscaled(arena,0,0);
                Doors(game.Here);
                foreach (int x in new[] { 100,380 })
                    foreach (int y in new[] { 53,265 })
                    {
                        int bob = (int)(2*Math.Sin(x+y+game.Time*10));
                        Oval(x,y-3,5,6,0xf2692f);
                        Box(x-2,y-11+bob,4,9,0xffbe44);
                        Box(x-3,y-5,6,6,Gold);
                        Box(x-1,y-6+bob,2,7,0xffffd9);
                    }
                for (int i = 0; i < 26; i++)
                {
                    int x = 42+(i*173)%390, y = 258-(int)((game.Time*8+i*53)%177);
                    Box(x,y,1+i%2,1,Gold,120+(int)(100*Math.Sin(i+game.Time*2)));
                }
                foreach (var rock in game.Here.Rocks)
                {
                    int x = (int)rock.X, y = (int)rock.Y;
                    Oval(x,y+6,13,5,Ink,180);
                    Block(x-9,y-9,17,16,stone);
                    Block(x-4,y-12,11,9,stone);
                    Block(x+2,y-3,9,12,stone);
                    Box(x-6,y-9,6,3,moss);
                    Box(x-5,y-9,2,2,accent);
                }
                foreach (var drop in game.Here.Drops) DrawDrop(drop,game.Time);
                foreach (var enemy in game.Here.Enemies) DrawEnemy(enemy,game);
                DrawPlayer(game);
                foreach (var s in game.Shots)
                {
                    int x = (int)s.Pos.X, y = (int)s.Pos.Y;
                    int color = s.Hostile ? Red : Mint;
                    Oval(x-(int)(s.Speed.X*.02),y-(int)(s.Speed.Y*.02),3,3,color,120);
                    Oval(x,y,5,5,Ink);
                    Oval(x,y,4,4,color);
                    Box(x-2,y-2,3,3,0xffffff);
                }
                if (game.Blast > 0)
                {
                    int r = (int)(84*(1-game.Blast/.27f));
                    using (var pen = new Pen(RGB(Gold), 2))
                        g.DrawEllipse(pen,game.BlastOrigin.X-r,game.BlastOrigin.Y-r,r*2,r*2);
                }
                foreach (var p in game.Sparks) Box((int)p.Pos.X,(int)p.Pos.Y,2,2,p.Color);
                Hud(game);
                if (game.State != Phase.Playing) Box(0,0,480,300,Ink,210);
            }

            g = output;
            var state = g.Save();
            float scale = Math.Min(size.Width/480f,size.Height/300f);
            g.TranslateTransform((size.Width-480*scale)/2,(size.Height-300*scale)/2);
            g.ScaleTransform(scale,scale);
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            int shake = (int)(game.Shake*19*Math.Sin(game.Time*75));
            g.DrawImage(scene,new Rectangle(shake,0,480,300),0,0,480,300,GraphicsUnit.Pixel);
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            Labels(game);
            g.Restore(state);
        }

        void Hud(Game game)
        {
            Box(0,0,480,33,Ink);
            for (int i = 0; i < game.MaxHp; i++)
                Sprite(Heart,16+11*i,11,i < game.Hp ? Red : 0x434456,0x95243e,0);
            Coin(16,24);
            Bomb(54,24);
            for (int j = 0, at = 0; j < game.Inventory.Length; j++)
                for (int i = 0; i < game.Inventory[j]; i++,at++)
                    Sprite(Gem,360+at*10,16,Gems[j],0x6b4766,0);
            foreach (var room in game.Rooms)
            {
                if (!room.Visited && !room.Exits.Any(n => n != null && n.Visited)) continue;
                int x = 448+room.X*10, y = 16+room.Y*6;
                for (int i = 0; i < 4; i++)
                {
                    if (room.Exits[i] == null || !room.Visited) continue;
                    Box(x+(int)Room.Directions[i].X*5-1,y+(int)Room.Directions[i].Y*3-1,3,2,0x626480);
                }
                Box(x-4,y-2,8,5,room == game.Here ? 0xffffff : RoomColor(room),room.Visited ? 255 : 146);
                if (!room.Visited) Box(x-3,y-1,6,3,Ink);
                if (room == game.Here) Box(x-2,y-1,4,3,0x28636b);
            }
            if (game.Intro)
            {
                for (int side = -1; side < 2; side+=2)
                {
                    Box(240+side*104-18,103,36,1,Gold,172);
                    Sprite(Gem,240+side*87,103,Gold,0xd37730,0);
                }
            }
            Box(0,282,480,18,Ink);
            if (game.Here.Kind == RoomKind.Boss && !game.Here.Clear)
            {
                var boss = game.Here.Enemies[0];
                Box(154,288,236,6,0x442337);
                Box(154,288,236*boss.Hp/boss.MaxHp,6,Red);
            }
        }

        void TextAt(string text, float x, float y, float height, int color, bool bold = false)
        {
            using (var font = new Font("Microsoft YaHei UI",height,
                bold ? FontStyle.Bold : FontStyle.Regular,GraphicsUnit.Pixel))
            using (var fmt = new StringFormat { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center })
            {
                brush.Color = RGB(Ink);
                g.DrawString(text,font,brush,x+1,y+(height > 14 ? 2 : 1),fmt);
                brush.Color = RGB(color);
                g.DrawString(text,font,brush,x,y,fmt);
            }
        }

        void Labels(Game game)
        {
            if (game.State != Phase.Playing)
            {
                bool paused = game.State == Phase.Paused;
                TextAt(paused ? "已暂停" : game.State == Phase.Won ? "烬灯重燃" : "灯火熄灭",
                    240,112,25,Gold,true);
                TextAt(string.Format("第 {0} 层     ·     击败 {1}     ·     金币 {2}     ·     遗物 {3}",
                    game.Floor,game.Kills,game.Coins,game.Inventory.Sum()),240,150,10,0xfff3dc);
                TextAt(string.Format("伤害 {0}     ·     移速 {1}     ·     种子 {2:X8}",
                    game.Damage,game.Speed,game.Seed),240,169,9,0xc4c9d5);
                TextAt((paused ? "Esc  继续       " : "") + "R  新地图       F2  同种子重开",240,201,10,Mint,true);
                return;
            }
            TextAt(game.Coins.ToString("00"),32,24,9,Gold,true);
            TextAt(game.Bombs.ToString("00"),70,24,9,0xc1d1e1,true);
            TextAt("第 " + game.Floor + " 层    ·    " + Game.Floors[game.Floor-1],240,16,11,Gold,true);
            if (game.Intro)
            {
                TextAt("烬 灯 秘 窟",240,102,24,0xffdfa3,true);
                TextAt("E M B E R    H O L L O W",240,123,8,Mint,true);
                TextAt("走向发光的门，探索秘窟",240,222,10,0xfff2da,true);
            }
            Room room = game.Here;
            if (room.Kind == RoomKind.Boss && !room.Clear)
                TextAt(Game.Keepers[game.Floor-1],108,291,9,0xffcabc,true);
            else
                TextAt("WASD  移动       方向键  射击       空格  震爆       Esc  暂停       R  重开",240,291,8,0xbecedd,true);
            if (game.MessageTime > 0)
                TextAt(game.Message,240,95,11,Gold,true);
            else if (room.Kind == RoomKind.Shrine && room.Drops.Count > 0)
                TextAt("祭坛    ·    靠近选择一件遗物",240,95,10,Gold,true);
            else if (room.Kind == RoomKind.Shop)
                TextAt("商店    ·    靠近自动购买",240,95,10,Mint,true);
            foreach (var d in room.Drops)
            {
                if (d.Kind == Loot.Portal)
                    TextAt("踏入光环，前往下一层",240,199,10,Mint,true);
                else if (d.Kind == Loot.Relic || d.Price > 0)
                {
                    string name = d.Kind == Loot.Relic ? Game.Relics[d.Id] :
                        d.Kind == Loot.Bomb ? "震爆" : "生命";
                    if (d.Price > 0) name += "  " + d.Price + " 金";
                    TextAt(name,d.Pos.X,d.Pos.Y+18,9,game.Coins < d.Price ? 0xff9184 : Gold,true);
                    if (d.Kind == Loot.Relic)
                        TextAt(Game.Effects[d.Id],d.Pos.X,d.Pos.Y+32,8,0xdefff9);
                }
            }
        }
    }
}
