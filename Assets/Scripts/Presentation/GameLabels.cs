using System.Linq;
using UnityEngine;

namespace DesktopRogue
{
    internal sealed class GameLabels
    {
        const int Ink = 0x10131f, Gold = 0xffd582, Mint = 0x6fffe0;
        readonly GUIStyle style;
        float scale, left, top;

        public GameLabels(Font font)
        {
            style = new GUIStyle { font = font, alignment = TextAnchor.MiddleCenter, wordWrap = false };
        }

        static Color32 RGB(int c) => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);

        void TextAt(string text, float x, float y, float height, int color, bool bold = false)
        {
            style.fontSize = Mathf.Max(1, Mathf.RoundToInt(height * scale));
            style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            var bounds = new Rect(Mathf.Round(left + (x-240)*scale),
                Mathf.Round(top + (y-height)*scale), 480*scale, height*2*scale);
            var shadow = bounds;
            shadow.position += new Vector2(scale,(height > 14 ? 2 : 1)*scale);
            style.normal.textColor = RGB(Ink);
            GUI.Label(shadow,text,style);
            style.normal.textColor = RGB(color);
            GUI.Label(bounds,text,style);
        }

        Preferences keys;
        static readonly string[] Actions={"向上","向下","向左","向右","向上射击","向下射击","向左射击","向右射击","震爆","法器","地图","音乐音量","震动","低闪烁","重置按键"};
        void Help()
        {
            TextAt("提灯人手册",240,24,17,Gold,true);
            void Row(int i,string label,string value)
            {
                int y=65+i*29;
                TextAt(label,102,y,10,i<3?Mint:Gold,true);
                TextAt(value,295,y,9,0xffefdc);
            }
            Row(0,"移动 / 射击",keys.Name(0)+" "+keys.Name(1)+" "+keys.Name(2)+" "+keys.Name(3)+
                " 移动      "+keys.Name(4)+" "+keys.Name(5)+" "+keys.Name(6)+" "+keys.Name(7)+" 射击");
            Row(1,"震爆 / 法器",keys.Name(8)+" 破岩清弹，紫裂纹旁开暗室     "+keys.Name(9)+" 满三格施放");
            Row(2,"导航",keys.Name(10)+" 地图与背包    F3 成长    I 图鉴    K 改键与视听");
            Row(3,"补给","清房可回血，金门祭坛二选一，夜市中也可选择奖励");
            Row(4,"试炼","清战斗房拿钥匙，青门过两波后返回暗室探秘");
            Row(5,"过层","击败红门守卫，踏入光环选路，完成第五章");
            Row(6,"续局","安全房自动保存，选人页 F 选档，L 读档");
            TextAt("F1 / Esc  返回       F11  全屏切换       v"+Application.version,240,279,9,Mint,true);
        }

        void Options()
        {
            TextAt("操作与视听",240,25,17,Gold,true);
            for(int i=0;i<Actions.Length;i++)
            {
                int x=25+220*(i/8),y=62+24*(i%8);
                string value=i<11?keys.Name(i):i==11?keys.Music*10+"%":i==12?(keys.Shake?"开":"关"):
                    i==13?(keys.Calm?"开":"关"):"Enter";
                TextAt(Actions[i],x+54,y,10,i==keys.Row?Gold:0xcedbe9,true);
                TextAt(i==keys.Row && keys.Waiting?"…":value,x+158,y,10,Mint,true);
            }
            TextAt(keys.Waiting?(keys.Tip!=""?keys.Tip:"按下新键，Esc 取消"):"上下选择    Enter 改键    左右调整    K / Esc 保存返回",240,270,10,Gold,true);
            TextAt("可用字母、方向键、空格、Tab、Shift、Ctrl      ·      M / I / R / K 保留",240,287,8,0xafc3d6);
        }

        void Journal(Progress p)
        {
            TextAt("成 就 与 传 承",240,29,20,Gold,true);
            TextAt("清房 "+p.Clears+"    ·    试炼 "+p.Trials+"    ·    守卫 "+p.Keepers+"    ·    通关 "+p.Wins+"    ·    失利 "+p.Losses,
                240,55,9,0xc5dce3);
            for(int i=0;i<Progress.Gifts.Length;i++)
            {
                int y=81+i*22;
                var item=Catalog.Items[(int)Progress.Gifts[i]];
                bool unlocked=p.Unlocked(i);
                TextAt(item.Name,87,y,10,unlocked ? item.Color : 0x8792ab,true);
                TextAt(Progress.Goals[i]+(i==0 && !unlocked ? "  "+p.Clears+"/3" : ""),
                    223,y-5,8,0xfff0d5,true);
                TextAt(item.Effect,223,y+5,7,0xb9cadd);
                TextAt(!unlocked ? "未解锁" : p.Gift==i ? "已装备" : "可装备",
                    388,y,10,!unlocked ? 0x8792ab : p.Gift==i ? Mint : Gold,true);
            }
            TextAt("开局携带  ·  "+p.GiftName+"      仅新局生效",240,259,9,Mint,true);
            TextAt("A / D  切换遗物       U / Esc  返回",240,286,10,0xfff0d5,true);
        }

        void SlotMenu(SaveStore[] slots,int active,int cursor)
        {
            TextAt("冒 险 档 案",240,27,18,Gold,true);
            for(int i=0;i<slots.Length;i++)
            {
                var slot=slots[i];
                var p=slot.Data;
                int y=82+65*i;
                int color=slot.ReadOnly?0xff9184:i==cursor?Gold:0xb0c3d4;
                TextAt("档案 0"+(i+1),102,y-8,11,color,true);
                TextAt(slot.ReadOnly?"只读":i==active?"使用中":slot.Exists?"已保存":"新档案",102,y+10,8,Mint);
                string status=p.HasRun?p.ResumeLabel:slot.Exists?"暂无续局":"开启一段新旅程";
                TextAt(slot.Notice!=""?slot.Notice:status,282,y-10,10,slot.Notice!=""?0xff9184:0xfff1db,true);
                TextAt("清房 "+p.Clears+"   ·   试炼 "+p.Trials+"   ·   通关 "+p.Wins+"   ·   传承 "+
                    Enumerable.Range(0,Progress.Gifts.Length).Count(p.Unlocked)+"/"+Progress.Gifts.Length,
                    282,y+10,9,0xb2c8da);
            }
            TextAt("W / S  选择       Enter  使用档案       F / Esc  返回",240,279,10,Mint,true);
        }

        static readonly string[] HeroMottos = {
            "“灯油还够再熬一夜。”",
            "“只要脚步不停，梦就追不上我。”",
            "“别眨眼，直视它。”",
            "“即使在梦底，星辰也有刻度。”",
            "“越是发冷，越不会睡着。”",
            "“碎掉的光，也能缝回来。”"
        };

        void Selection(Game game,Progress p,string confirm,int active)
        {
            TextAt("烬 灯 秘 窟",240,24,20,Gold,true);
            TextAt("M  音效 "+p.SoundLabel,65,17,8,0xc5dce3);
            TextAt("F  档案 0"+(active+1),65,34,9,Mint,true);
            TextAt("U  传承手记",415,17,9,Mint,true);
            TextAt("I  物品图鉴",415,34,9,Gold,true);
            TextAt(p.HasRun ? "L  继续冒险    ·    "+p.ResumeLabel : "E M B E R    H O L L O W     /     无梦之眠 · 选择清醒执念",
                240,52,p.HasRun?10:8,p.HasRun?Mint:0xc5dce3,true);
            for (int i=0; i<Catalog.Heroes.Length; i++)
            {
                var h=Catalog.Heroes[i];
                int x=45+i*78;
                TextAt((i+1)+"   "+h.Name,x,162,11,h.Color,true);
                TextAt(h.Trait,x,182,8,0xffedcf);
                TextAt("生命 "+h.Hp+"   伤害 "+h.Damage,x,198,8,0xc9cfdf);
            }
            var hero = game.Stats;
            var charm = Catalog.Charms[(int)hero.Active];
            int heroIdx = (int)game.Character;
            if (heroIdx >= 0 && heroIdx < HeroMottos.Length)
                TextAt(HeroMottos[heroIdx],240,220,8,0xd9d2e9);
            TextAt(keys.Name(9)+"   "+charm.Name+"   ·   "+charm.Effect,240,237,9,hero.Color,true);
            TextAt("移速 "+hero.Speed+"     ·     发射间隔 "+hero.Delay.ToString("0.00")+" 秒     ·     震爆 "+game.Bombs,
                240,249,8,0xffedae);
            TextAt("B  开局遗物   ·   "+p.GiftName+"       F3  成长与结契       K  操作与视听",240,262,9,Mint,true);
            TextAt(confirm!="" ? "再次确认出发将覆盖续局    ·    Esc 取消" :
                "A / D  切换     1 – 6  选择     Enter  新冒险     F1  手册     Esc  标题",240,286,10,confirm!="" ? 0xff997a : 0xfff0d5,true);
        }

        static readonly string[] RoomNames = { "起","战","祭","商","王","秘","试","库","泉","锻","星","市","蚀","巡" };

        void Atlas(Game game)
        {
            TextAt("第 "+game.Floor+" 章   ·   "+game.Area.Name,119,30,13,Gold,true);
            foreach(var r in game.Rooms)
            {
                if (r.Sealed || (!r.Visited && !r.Exits.Any(n => n != null && n.Visited))) continue;
                string label = r == game.Here ? "你" : RoomNames[(int)r.Kind];
                TextAt(label,118+r.X*22,140+r.Y*19,8,r==game.Here?Gold:0xf1e6db,true);
            }
            string shape=game.Here.Shape switch {
                RoomShape.Nook=>"小室",RoomShape.Gallery=>"横廊",RoomShape.Shaft=>"纵廊",
                RoomShape.Hall=>"大厅",RoomShape.Elbow=>"L形房",RoomShape.Cross=>"十字房",RoomShape.Tee=>"T形房",_=>"标准间"
            };
            TextAt(shape+"   ·   已探索 "+game.Rooms.Count(r=>r.Visited)+" / "+game.Rooms.Count,119,254,9,Mint);
            TextAt("试：清战斗房取钥匙  ·  秘：震爆破墙",119,239,8,0xd3cbdc);
            TextAt(game.Stats.Name + "   /   遗物  "+game.RelicCount,350,30,12,game.Stats.Color,true);
            var a = Catalog.Charms[(int)game.Active];
            TextAt(keys.Name(9)+"  "+a.Name+"   "+game.Charge+"/3    "+a.Effect,359,52,9,a.Color,true);
            int line=0,skip=keys.BagPage*Game.BagRows;
            for(int i=0;i<game.Inventory.Length;i++)
            {
                if(game.Inventory[i]==0) continue;
                if(skip>0) { skip--; continue; }
                if(line==Game.BagRows) break;
                var item=Catalog.Items[i];
                TextAt(item.Name+"  ×"+game.Inventory[i]+"     "+item.Effect,360,71+line*10,8,item.Color,true);
                line++;
            }
            if(game.BagPages>1) TextAt("A / D  ·  PgUp / PgDn   "+(keys.BagPage+1)+" / "+game.BagPages,350,226,8,Mint,true);
            if(line==0) TextAt("去金色祭坛选择第一件遗物",350,135,9,0xbbc6d7);
            TextAt("伤害 "+game.Damage+"   ·   移速 "+game.Speed+"   ·   护盾 "+game.Shield,350,246,8,0xffefd1);
            if(game.Resonance.Length>0) TextAt("共鸣  "+game.Resonance,350,258,8,Gold,true);
            TextAt("清房充能 +"+(1+game.Count(Relic.Battery)*(int)Catalog.Items[(int)Relic.Battery].Power)+"      ·      I  图鉴      ·      "+keys.Name(10)+" / Esc  返回",240,276,9,Mint,true);
        }

        void Study(Game g)
        {
            int hero=(int)g.Character;
            bool preview=g.State==Phase.Select;
            TextAt(g.Stats.Name+"  ·  灯火成长",113,22,15,g.Stats.Color,true);
            TextAt((g.Rank==3?"已满阶":"击败 "+g.Kills+" / "+g.NextRank)+"      可用 "+g.Points+" 点",355,22,11,Gold,true);
            TextAt(Game.Links[hero].name+"  ·  专术 "+g.ArtRank,126,56,11,g.StudyRow==0?Gold:Mint,true);
            TextAt("每 8 / 6 / 4 轮施放本命招式",126,73,9,0xffefd9);
            TextAt("心火  ·  "+g.HeartRank,354,56,11,g.StudyRow==1?Gold:Mint,true);
            TextAt("生命上限与当前生命各加 1",354,73,9,0xffefd9);
            TextAt("成对借用每 9 轮触发  ·  已学专术缩短 1 轮  ·  守卫战间隔翻倍",240,97,9,Mint,true);
            for(int i=0;i<Game.Links.Length;i++)
            {
                var r=Game.Links[i];
                int y=121+i*26, period=g.Interval(i);
                TextAt((i==hero?"本命 ":"")+r.name,51,y,9,Catalog.Heroes[i].Color,true);
                TextAt(Catalog.Items[(int)r.a].Name,126,y,9,g.Count(r.a)>0?Mint:0xd7d0df,true);
                TextAt(Catalog.Items[(int)r.b].Name,199,y,9,g.Count(r.b)>0?Mint:0xd7d0df,true);
                TextAt(r.effect,309,y,9,0xffefd9);
                TextAt(period>0?"每 "+period+" 轮":g.Count(r.a)+g.Count(r.b)>0?"缺一件":"未结契",426,y,9,period>0?Mint:Gold,true);
            }
            string hint=preview?"选人预览":g.State==Phase.Lost || g.State==Phase.Won?"本局结束":
                !g.Here.Clear?"清房后可加点":g.Points==0?"暂无可用点数":"A / D  选择    Enter  投入一点";
            TextAt("击败 18 / 65 / 115 名敌人各得一点  ·  本局有效，投入后不可撤回",240,265,8,0xd7d0df);
            TextAt(hint+"      F3 / Esc  返回",240,283,10,Gold,true);
        }

        void Guide(Game game)
        {
            if(game.Book==Game.RecipePage)
            {
                TextAt("进化图鉴",70,22,16,Gold,true);
                TextAt("集齐三件自动生效",237,22,10,Mint,true);
                TextAt(Game.BookPages+" / "+Game.BookPages,417,22,11,Gold,true);
                for(int i=0;i<Game.Recipes.Length;i++)
                {
                    int y=59+i*37;
                    var r=Game.Recipes[i];
                    TextAt(r.name,48,y,11,Gold,true);
                    for(int j=0;j<3;j++)
                    {
                        int id=(int)(j==0?r.first:j==1?r.second:r.third);
                        bool held=game.State!=Phase.Select && game.Inventory[id]>0;
                        TextAt(Catalog.Items[id].Name,93+j*55,y+8,8,held?Mint:0xfff1da,true);
                    }
                    TextAt(r.effect,312,y,9,0xffefd9);
                    if(game.State!=Phase.Select) TextAt(game.Ingredients(i)==3?"生效":game.Ingredients(i)+" / 3",
                        435,y,9,game.Ingredients(i)==3?Mint:Gold,true);
                }
                TextAt("A / D  翻页      ·      I / Esc  返回",240,282,9,Mint,true);
                return;
            }
            Game.Entry(game.Book,0,out bool active);
            TextAt("烬灯图鉴",70,22,16,Gold,true);
            TextAt(active?"主动法器  /  15":"被动遗物  /  50",237,22,10,Mint,true);
            TextAt((game.Book+1)+"   /   "+Game.BookPages,417,22,11,Gold,true);
            for(int i=0;i<Game.Rows;i++)
            {
                var item=Game.Entry(game.Book,i,out bool charm);
                if(item==null) break;
                int y=53+i*22;
                var id=(Relic)item.Id;
                string source=charm?"商店"+(Catalog.Heroes.Any(h=>(int)h.Active==item.Id)?" / 初始":""):
                    (Catalog.ShrinePool.Contains(id)?"祭 ":"")+(Catalog.ShopPool.Contains(id)?"商 ":"")+
                    (Catalog.SecretPool.Contains(id)?"秘 试":"");
                TextAt(item.Grade,45,y,8,item.Tint,true);
                TextAt(item.Name,108,y,10,item.Color,true);
                TextAt(item.Effect,252,y,9,0xfff0d8);
                TextAt(source,396,y,8,0xb7c8df);
                if(game.State!=Phase.Select && (charm?(int)game.Active==item.Id:game.Inventory[item.Id]>0))
                    TextAt(charm?"装备":"×"+game.Inventory[item.Id],445,y,8,Mint,true);
            }
            TextAt("A / D  翻页      ·      末页查看全部进化配方      ·      I / Esc  返回",240,282,9,Mint,true);
        }

        static readonly string[] Dreams={
            "镇上的第一盏灯醒了。","水晶把一点微光折成千重。","水下仍有钟声。",
            "炉火在梦里呼吸。","石墙记得每一个名字。","花在无人的夜里盛开。",
            "裂隙尽头，有人在等你。","让黎明重新出发。","把灯芯带出长夜。"
        };

        public void Chapter(Game game)
        {
            scale=Mathf.Min(Screen.width/(float)PixelScene.Width, Screen.height/(float)PixelScene.Height);
            left=(Screen.width-PixelScene.Width*scale)/2;
            top=(Screen.height-PixelScene.Height*scale)/2;
            var old=GUI.color;
            GUI.color=RGB(Ink);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=old;
            TextAt("第 "+game.Floor+" 章    ·    "+game.Area.Name,240,122,22,Gold);
            TextAt(Dreams[(int)game.Location],240,164,12,0xd9d2e9);
            TextAt("任意键跳过",240,244,9,Mint);
        }

        public void Draw(Game game,SaveStore[] slots,int activeSlot,int cursor,bool journal,string confirm,string hint,string reward,Preferences prefs)
        {
            Progress p=slots[activeSlot].Data;
            string notice=slots[activeSlot].Notice;
            scale = Mathf.Min(Screen.width/(float)PixelScene.Width, Screen.height/(float)PixelScene.Height);
            left = (Screen.width - PixelScene.Width*scale)/2;
            top = (Screen.height - PixelScene.Height*scale)/2;
            keys=prefs;
            if(game.StudyRow>=0) { Study(game); return; }
            if(keys.Help) { Help(); return; }
            if(keys.Open) { Options(); return; }
            if(game.Book>=0) { Guide(game); return; }
            if (game.State == Phase.Select)
            {
                if(cursor>=0) { SlotMenu(slots,activeSlot,cursor); return; }
                if(journal) Journal(p); else Selection(game,p,confirm,activeSlot);
                if(notice!="") TextAt(notice,240,67,8,0xff967c,true);
                return;
            }
            if(notice!="") TextAt(notice,240,40,8,0xff967c,true);
            if (game.State == Phase.Atlas) { Atlas(game); return; }
            if (game.State != Phase.Playing)
            {
                bool paused = game.State == Phase.Paused;
                TextAt(paused ? "已暂停" : game.State == Phase.Won ? "烬灯重燃" : "灯火熄灭",
                    240,112,25,Gold,true);
                if (!paused)
                {
                    string epilogue = game.State == Phase.Won
                        ? (game.Location == Region.Spire
                            ? "虚假的永昼已碎，提灯镇将在真正的黎明醒来"
                            : "长夜交还了灯芯，晨光正顺着九重梦茧升起")
                        : "微光暂熄，意识被梦雾拉回了苔灯地窖";
                    TextAt(epilogue,240,135,8,0xd9d2e9);
                }
                TextAt(string.Format("第 {0} 章     ·     击败 {1}     ·     金币 {2}     ·     遗物 {3}",
                    game.Floor,game.Kills,game.Coins,game.RelicCount),240,150,10,0xfff3dc);
                TextAt(string.Format("伤害 {0}     ·     移速 {1}     ·     种子 {2:X8}",
                    game.Damage,game.Speed,game.Seed),240,169,9,0xc4c9d5);
                TextAt(paused ? hint : reward,240,187,9,Gold,true);
                TextAt(confirm!="" ? "再按 "+confirm+" 将覆盖续局    ·    Esc 取消" :
                    (paused ? "Esc  继续       " : "") + "R  新地图       F2  同种子重开      C  选人      Backspace  标题",
                    240,211,10,confirm!="" ? 0xff997a : Mint,true);
                TextAt("F3  成长    I  图鉴     M  音效 "+p.SoundLabel+"     - / +  音量      ·      通关 "+p.Wins+" 次",
                    240,239,9,0xc5dce3);
                return;
            }
            if(game.Ready) TextAt("蓄力就绪",150,42,8,Gold,true);
            if(game.MaxHp>10) TextAt(game.Hp+" / "+game.MaxHp,46,11,9,0xffc4be,true);
            if(game.HasKey) TextAt("试炼钥匙",55,41,8,0x42e8ff,true);
            TextAt(game.Coins.ToString("00"),32,24,9,Gold,true);
            TextAt(game.Bombs.ToString("00"),70,24,9,0xc1d1e1,true);
            TextAt("第 " + game.Floor + " 章    ·    " + game.Area.Name,245,16,11,Gold,true);
            var active = Catalog.Charms[(int)game.Active];
            TextAt(keys.Name(9)+"  " + active.Name,150,12,8,active.Color,true);
            if(game.Shield > 0) TextAt("盾 +" + game.Shield,102,24,8,0x97cdff,true);
            if (game.Intro)
            {
                TextAt("烬 灯 秘 窟",240,102,24,0xffdfa3,true);
                TextAt("E M B E R    H O L L O W",240,123,8,Mint,true);
                TextAt("无梦之眠   ·   吞噬星火的九重茧",240,136,8,0xd9d2e9);
                TextAt("走向发光的门，探索秘窟    ·    F1 手册",240,222,10,0xfff2da,true);
            }
            Room room = game.Here;
            if (room.Guardian && !room.Clear)
                TextAt((room.Kind==RoomKind.Sentinel?Game.Sentinels[game.Floor-1]:room.Kind==RoomKind.Eclipse?"蚀月织王":game.Area.Keeper)+(room.Enemies[0].Ascended?"  II":"  I"),108,291,9,0xffcabc,true);
            else
                TextAt(keys.Name(8)+" 震爆      "+keys.Name(9)+" 法器      "+keys.Name(10)+" 地图      F3 成长"+(game.Points>0?" +"+game.Points:"")+"      K 设置      Esc 暂停",240,291,8,0xbecedd,true);
            if (game.MessageTime > 0)
                TextAt(game.Message,240,95,11,Gold,true);
            else if (room.Kind == RoomKind.Shrine && room.Drops.Count > 0)
                TextAt("祭坛    ·    靠近选择一件遗物",240,95,10,Gold,true);
            else if(room.Clockwork && !room.Clear)
                TextAt(game.PlateDown?"电阵已关闭":game.ChargeTime>=2.15f && game.ChargeTime<3?
                    "电阵即将放电":"蓝色踏板可关闭电阵",240,52,9,game.PlateDown?Mint:Gold,true);
            else if(room.Kind==RoomKind.Bazaar)
                TextAt(room.Drops.Any(d=>d.Kind==Loot.Offer)?"夜市  ·  靠近一侧选定交易":"夜市  ·  交易已定",240,98,10,Gold,true);
            else if(room.Kind==RoomKind.Eclipse && room.Clear)
                TextAt("月蚀已散  ·  回夜市继续探索",240,98,10,Mint,true);
            else if(room.Kind==RoomKind.Observatory)
                TextAt(room.Clear?(room.Drops.Count>1?"观星台  ·  遗物二选一":"观星台  ·  星阵已平息"):
                    "观星台  ·  星阵  "+room.Wave+" / 2",240,95,10,0x91eaff,true);
            else if(room.Kind==RoomKind.Spring)
                TextAt(room.Drops.Count==0?"泉水已用尽":"泉室  ·  靠近恢复两点生命并充满法器",240,95,10,Mint,true);
            else if(room.Kind==RoomKind.Forge)
                TextAt(room.Drops.Count==0?"锻炉已熄灭":"锻坊  ·  靠近花费三金获得两层护盾",240,95,10,Gold,true);
            else if(room.Kind==RoomKind.Trial)
                TextAt(room.Clear?"试炼完成":"烬灯试炼    "+room.Wave+" / 2",240,92,10,0x42e8ff,true);
            else if (room.Kind == RoomKind.Shop)
                TextAt("商店   ·   靠近购买，法器将替换",158,93,9,Mint,true);
            else if (room.Kind == RoomKind.Secret)
                TextAt("暗室   ·   失落的赠礼",240,95,10,0xe1afff,true);
            else if (room.Kind == RoomKind.Boss && room.Clear)
                TextAt("踏入光环，选择下一章",240,103,11,Gold,true);
            else if (room.Kind == RoomKind.Battle && !room.Clear && room.Patches.Count > 0)
                TextAt(game.Area.Feature,240,52,8,game.Area.Accent,true);
            if(room.Kind==RoomKind.Bazaar)
                TextAt(game.EclipseReady?"月门已开  ·  挑战蚀月织王":"完成试炼和观星台，开启月门",240,231,9,0xefafff,true);
            if(game.Night && room.Kind==RoomKind.Shop && !room.Refreshed)
                TextAt("换货  2 金",158,224,8,Gold,true);
            if(room.Kind==RoomKind.Spring || room.Kind==RoomKind.Forge)
            {
                var star=game.Rooms.Find(r=>r.Kind==RoomKind.Observatory);
                if(star!=null) TextAt(star.Sealed?"泉与火相遇，锻坊星门开启":"锻坊星门已开启",240,231,9,0xb2e3ff,true);
            }
            foreach (var d in room.Drops)
            {
                if(d.Kind==Loot.Offer)
                    TextAt(Game.Offers[d.Id],d.Pos.X,d.Pos.Y+23,9,d.Id==5?0xff9991:Gold,true);
                else if(d.Kind==Loot.Gate)
                    TextAt(d.Id==0?"金色回廊":d.Id==1?"返回暗室":"前往守卫",d.Pos.X,d.Pos.Y+17,9,Gold,true);
                else if (d.Kind == Loot.Portal)
                {
                    Chapter next = Catalog.Regions[(int)Catalog.Route(game.Floor+1,d.Id)];
                    TextAt(next.Name,d.Pos.X,197,11,next.Accent,true);
                    TextAt(next.Feature + "  ·  " + next.Keeper,d.Pos.X,213,8,0xffedcd);
                }
                else if (d.Kind == Loot.Charm)
                {
                    var charm = Catalog.Charms[d.Id];
                    TextAt(charm.Grade+"  "+keys.Name(9)+" " + charm.Name + "  " + d.Price + " 金",d.Pos.X,d.Pos.Y+17,8,
                        game.Coins<d.Price ? 0xff9184 : charm.Color,true);
                    TextAt(charm.Effect,d.Pos.X,d.Pos.Y+28,7,0xdefff9);
                }
                else if (d.Kind == Loot.Relic || d.Price > 0)
                {
                    string name = d.Kind == Loot.Relic ? Catalog.Items[d.Id].Name :
                        d.Kind == Loot.Ward ? "护盾" : d.Kind == Loot.Bomb ? "震爆" : "生命";
                    if(d.Kind==Loot.Relic) name=Catalog.Items[d.Id].Grade+"  "+name;
                    if (d.Price > 0) name += "  " + d.Price + " 金";
                    TextAt(name,d.Pos.X,d.Pos.Y+18,9,game.Coins < d.Price ? 0xff9184 : Gold,true);
                    if (d.Kind == Loot.Relic)
                        TextAt(Catalog.Items[d.Id].Effect,d.Pos.X,d.Pos.Y+32,8,0xdefff9);
                }
            }
        }
    }
}
