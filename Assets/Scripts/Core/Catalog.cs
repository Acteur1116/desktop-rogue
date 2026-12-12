using System;
using System.Linq;

namespace DesktopRogue
{
    internal enum Hero { Lantern = 0, Falcon = 1, Bulwark = 2, Oracle = 3, Frost = 4, Weaver = 5 }
    internal enum Charm { Bloom = 0, Gale = 1, Aegis = 2, Nova = 3,
        Blizzard = 4, Wildfire = 5, Miasma = 6, Barrier = 7, Volley = 8, Cross = 9, Chain = 10, Forge = 11, Trade = 12, Clock = 13, Comet = 14 }
    internal enum Relic { Ruby = 0, Feather = 1, Moons = 2, Wick = 3, Bell = 4, Magnet = 5, Needle = 6, Prism = 7, Frost = 8, Furnace = 9, Coin = 10, Halo = 11, Quill = 12, Mercy = 13,
        Venom = 14, Ember = 15, Ice = 16, Shock = 17, Shard = 18, Lens = 19, Focus = 20, Sprite = 21, Orbit = 22, Curse = 23, Oath = 24, Hunter = 25, Heavy = 26, Echo = 27, Back = 28, Snare = 29, Long = 30, Fang = 31, Cinder = 32, Shatter = 33, Copper = 34, Tide = 35, Shell = 36, Heart = 37, Battery = 38, Alms = 39, Pack = 40, Purse = 41, Cache = 42, Mail = 43, Spine = 44, Veil = 45, Sprint = 46, Still = 47, Last = 48, Crown = 49 }
    internal enum Region { Cellar = 0, Grotto = 1, Canal = 2, Foundry = 3, Crypt = 4, Garden = 5, Rift = 6, Spire = 7, Abyss = 8 }
    internal enum Terrain { Moss = 0, Crystal = 1, Water = 2, Heat = 3, Seal = 4, Thorns = 5, Void = 6, Light = 7, Shadow = 8 }

    [Serializable]
    internal sealed class HeroInfo
    {
        public int Id, Bombs;
        public string Name, Trait;
        public int Hp, Speed, Damage, Color;
        public float Delay;
        public Charm Active;
        public HeroInfo(int id, string name, string trait, int hp, int speed, int damage, float delay, int color, Charm active)
        {
            Id=id; Bombs=id==0 ? 5 : 3;
            Name=name; Trait=trait; Hp=hp; Speed=speed; Damage=damage; Delay=delay; Color=color; Active=active;
        }
    }

    [Serializable]
    internal sealed class ItemInfo
    {
        public int Id;
        public string Name, Description;
        public float Power;
        public int Quality, Weight;
        public int DrawWeight => Weight*(Quality==0?12:Quality==1?7:Quality==2?4:2);
        public string Grade => Quality==0?"普通":Quality==1?"精良":Quality==2?"稀有":"传说";
        public int Tint => Quality==0?0xcad4df:Quality==1?0x73e4be:Quality==2?0xd0a4ff:0xffd071;
        public string Effect => Description.Replace("{n}",Power.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture));
        public int Color;
        public ItemInfo(int id, float power, string name, string effect, int color,int quality)
        {
            Quality=quality; Weight=100;
            Id=id; Power=power; Name=name; Description=effect; Color=color;
        }
    }

    [Serializable]
    internal sealed class Chapter
    {
        public int Id;
        public string Name, Keeper, Feature;
        public int Tile, Stone, Moss, Accent, Layout;
        public Terrain Ground;
        public Monster[] Enemies;
        public Chapter(int id, string name, string keeper, string feature, Terrain ground, int layout,
            int tile, int stone, int moss, int accent, params Monster[] enemies)
        {
            Id=id; Name=name; Keeper=keeper; Feature=feature; Ground=ground; Layout=layout;
            Tile=tile; Stone=stone; Moss=moss; Accent=accent; Enemies=enemies;
        }
    }

    [Serializable]
    internal sealed class EnemyInfo
    {
        public int Id;
        public string Name;
        public int Hp, Growth;
        public float Speed, SpeedGrowth;
        public EnemyInfo(int id,string name,int hp,int growth,float speed,float speedGrowth=0)
        {
            Id=id; Name=name; Hp=hp; Growth=growth; Speed=speed; SpeedGrowth=speedGrowth;
        }
    }

    // Defaults are also a fixed v0.1 regression fixture. Gameplay loads the saved asset.
    [Serializable]
    internal sealed class ContentData
    {
        public EnemyInfo[] Monsters = {
            new EnemyInfo(0,"游火",3,1,28,5), new EnemyInfo(1,"独眼",5,1,19),
            new EnemyInfo(2,"甲虫",5,1,17), new EnemyInfo(3,"飞蛾",3,1,40,5),
            new EnemyInfo(4,"孢囊",5,1,21), new EnemyInfo(5,"图腾",7,1,0),
            new EnemyInfo(6,"幽影",5,1,43), new EnemyInfo(7,"守卫",44,24,19,3),
            new EnemyInfo(8,"回旋蝶",4,1,54), new EnemyInfo(9,"鸣钟兽",7,2,16)
        };
        public HeroInfo[] Heroes = {
            new HeroInfo(0,"守灯人","多带两枚震爆",6,110,2,.24f,0xffad42,Charm.Bloom),
            new HeroInfo(1,"巡风客","疾行 · 双发散射",4,139,1,.19f,0x63eddb,Charm.Gale),
            new HeroInfo(2,"铸甲师","重弹 · 天生穿透",8,90,4,.39f,0xff7757,Charm.Aegis),
            new HeroInfo(3,"占星师","星弹微追踪",5,115,2,.26f,0xd199ff,Charm.Nova),
            new HeroInfo(4,"霜行者","命中附带寒意",5,122,2,.25f,0x74dcff,Charm.Blizzard),
            new HeroInfo(5,"织灯师","每三轮追加双弹",6,105,2,.27f,0xff87b4,Charm.Barrier)
        };
        public ItemInfo[] Charms = {
            new ItemInfo(0,2f,"春露瓶","恢复 {n} 点生命",0x93ed8a, 0),
            new ItemInfo(1,5f,"风息笛","清除敌弹，疾射 {n} 秒",0x68dbe7, 1),
            new ItemInfo(2,4f,"铜镜","无敌 {n} 秒",0xffab5e, 1),
            new ItemInfo(3,12f,"星盘","全场敌人受 {n} 伤害",0xcf96ff, 2),
            new ItemInfo(4,3f,"寒钟","全场冻结{n}秒",0xa6eeff,2),
            new ItemInfo(5,5f,"火炬","全场点燃{n}秒",0xff845f,1),
            new ItemInfo(6,8f,"雾瓶","全场中毒{n}秒",0x9fff86,1),
            new ItemInfo(7,2f,"盾徽","护盾补至{n}点",0x93cbff,1),
            new ItemInfo(8,5f,"光环","十六向散射，每发{n}伤",0xffe584,1),
            new ItemInfo(9,10f,"十字灯","四向激光，每束{n}伤",0xe5a4ff,2),
            new ItemInfo(10,9f,"雷鼓","连锁打击至多五敌，各{n}伤",0xfff491,2),
            new ItemInfo(11,2f,"锻炉","补充{n}枚震爆",0xff984d,0),
            new ItemInfo(12,4f,"金秤","花3金币回复{n}生命",0xffe683,0),
            new ItemInfo(13,6f,"沙漏","全场减速{n}秒并清弹",0x9bb1f9,1),
            new ItemInfo(14,12f,"彗尾","瞄准激光{n}伤并点燃",0xff9d89,3)
        };
        public ItemInfo[] Items = {
            new ItemInfo(0,1f,"赤玉","伤害 +{n}",0xff655b, 0),
            new ItemInfo(1,20f,"燕羽","射击间隔 -{n}%",0x75e2ff, 1),
            new ItemInfo(2,1f,"双月","侧弹 +{n}",0xc38aff, 2),
            new ItemInfo(3,1f,"灯芯","生命上限 +{n}，回满",0xff9d43, 0),
            new ItemInfo(4,15f,"风铃","移速 +{n}",0x8bff89, 0),
            new ItemInfo(5,75f,"磁石","吸金币范围 +{n}",0xffd582, 0),
            new ItemInfo(6,1f,"银梭","穿透目标 +{n}",0xb3e3eb, 1),
            new ItemInfo(7,1f,"棱晶","撞墙反弹 +{n}",0x79c4ff, 1),
            new ItemInfo(8,0.6f,"霜露","命中减速时间 +{n} 秒",0x6bfff9, 1),
            new ItemInfo(9,6f,"炽核","震爆伤害 +{n}，补 2 枚",0xf78050, 1),
            new ItemInfo(10,1f,"金穗","战斗室额外掉 {n} 金",0xffcc53, 0),
            new ItemInfo(11,1f,"月环","每层护盾 +{n}，立即生效",0xa4afff, 2),
            new ItemInfo(12,40f,"墨翎","弹速 +{n}",0xf299d9, 0),
            new ItemInfo(13,1f,"苔芽","击败守卫额外回血 +{n}",0x84df75, 0),
            new ItemInfo(14,2f,"苦藤","施毒{n}秒，每秒2伤",0x8dec86,1),
            new ItemInfo(15,2f,"萤炭","点燃{n}秒，每秒4伤",0xff8952,1),
            new ItemInfo(16,1f,"冬葵","每四次命中冻结{n}秒",0x8deafa,2),
            new ItemInfo(17,3f,"电鳗","命中连锁{n}伤害",0xffe568,2),
            new ItemInfo(18,2f,"碎镜","命中分裂{n}枚碎片",0x9aedff,2),
            new ItemInfo(19,5f,"日棱","每四轮追加{n}伤激光",0xffb755,3),
            new ItemInfo(20,4f,"蓄光石","停火1秒后首轮伤害+{n}",0xece08c,1),
            new ItemInfo(21,2f,"星雀","跟随射击，伤害{n}",0x89dfff,2),
            new ItemInfo(22,3f,"卫星","环绕碰撞伤害{n}",0xd79eff,2),
            new ItemInfo(23,3f,"残烛","半血以下伤害+{n}",0xff7894,1),
            new ItemInfo(24,2f,"白誓","满血伤害+{n}",0xfef8de,1),
            new ItemInfo(25,3f,"王印","对守卫伤害+{n}",0xffbf6d,1),
            new ItemInfo(26,3f,"陨铁","伤害+{n}，间隔增加25%",0xdf9381,1),
            new ItemInfo(27,2f,"回声","每三轮追加{n}枚侧弹",0x78eee1,1),
            new ItemInfo(28,1f,"逆羽","向后追加{n}枚光弹",0xc4a2ed,0),
            new ItemInfo(29,6f,"牵星","追踪转向强度+{n}%",0xb7a0ff,2),
            new ItemInfo(30,1f,"远帆","光弹寿命+{n}秒",0x82d6e8,0),
            new ItemInfo(31,4f,"毒牙","追击中毒敌人+{n}伤害",0xa6fb7b,1),
            new ItemInfo(32,6f,"烽火","燃烧敌人死亡溅射{n}伤",0xf78962,2),
            new ItemInfo(33,5f,"裂冰","对减速或冻结目标+{n}伤",0x87d6fd,2),
            new ItemInfo(34,60f,"导线","连锁距离+{n}，附带1伤电弧",0xffc589,1),
            new ItemInfo(35,4f,"潮汐","震爆后疾射{n}秒",0x68ccf1,0),
            new ItemInfo(36,2f,"岩甲","震爆后无敌{n}秒",0xc6cdde,1),
            new ItemInfo(37,1f,"血契","每击败10敌回复{n}生命",0xff7da2,2),
            new ItemInfo(38,1f,"蓄电池","清房额外充能{n}格",0xc6f280,2),
            new ItemInfo(39,1f,"余粮","每章开始回复{n}生命",0xaceb89,0),
            new ItemInfo(40,1f,"药囊","红心额外回复{n}生命",0xfc899f,0),
            new ItemInfo(41,5f,"钱匣","立即获得{n}金币",0xffdc8a,0),
            new ItemInfo(42,3f,"砂袋","立即获得{n}震爆",0xdfab7e,0),
            new ItemInfo(43,2f,"锁甲","立即获得{n}护盾",0x97bafa,1),
            new ItemInfo(44,5f,"棘冠","受伤全场反击{n}伤害",0xef8977,1),
            new ItemInfo(45,1f,"暮纱","受击保护增加{n}秒",0xc29efb,1),
            new ItemInfo(46,35f,"疾靴","敌人存在时移速+{n}",0x83eca1,0),
            new ItemInfo(47,2f,"静水","静止射击伤害+{n}",0x81d4ff,1),
            new ItemInfo(48,4f,"独灯","仅剩1血时伤害+{n}",0xff8b80,2),
            new ItemInfo(49,2f,"星冕","每5件遗物伤害+{n}",0xe1afff,3)
        };

        public Relic[] ShrinePool = {
            Relic.Ruby, Relic.Feather, Relic.Moons, Relic.Wick, Relic.Needle,
            Relic.Prism, Relic.Frost, Relic.Halo, Relic.Quill, Relic.Bell,
            Relic.Venom, Relic.Ember, Relic.Ice, Relic.Shock, Relic.Shard, Relic.Lens, Relic.Focus, Relic.Sprite, Relic.Orbit, Relic.Curse, Relic.Oath, Relic.Heavy, Relic.Echo, Relic.Back, Relic.Snare, Relic.Long, Relic.Fang, Relic.Cinder, Relic.Shatter, Relic.Copper, Relic.Tide, Relic.Spine, Relic.Sprint, Relic.Still, Relic.Last, Relic.Crown
        };
        public Relic[] ShopPool = {
            Relic.Ruby, Relic.Magnet, Relic.Bell, Relic.Coin, Relic.Furnace,
            Relic.Mercy, Relic.Feather, Relic.Wick, Relic.Quill, Relic.Halo,
            Relic.Ember, Relic.Focus, Relic.Sprite, Relic.Curse, Relic.Oath, Relic.Hunter, Relic.Heavy, Relic.Echo, Relic.Back, Relic.Long, Relic.Copper, Relic.Tide, Relic.Shell, Relic.Heart, Relic.Battery, Relic.Alms, Relic.Pack, Relic.Purse, Relic.Cache, Relic.Mail, Relic.Veil, Relic.Sprint, Relic.Still
        };
        public Relic[] SecretPool = {
            Relic.Moons, Relic.Prism, Relic.Needle, Relic.Halo, Relic.Furnace, Relic.Frost,
            Relic.Venom, Relic.Ice, Relic.Shock, Relic.Shard, Relic.Lens, Relic.Orbit, Relic.Hunter, Relic.Snare, Relic.Fang, Relic.Cinder, Relic.Shatter, Relic.Shell, Relic.Heart, Relic.Battery, Relic.Purse, Relic.Cache, Relic.Mail, Relic.Spine, Relic.Veil, Relic.Last, Relic.Crown
        };

        // Index 0 opens every run. The next four pairs are independent choices.
        public Chapter[] Regions = {
            new Chapter(0,"苔灯地窖","苔冠守卫","苔藓石阵", Terrain.Moss,0,0x294146,0x45576a,0x367458,0x83c871,
                Monster.Wisp,Monster.Eye,Monster.Beetle),
            new Chapter(1,"紫晶洞窟","晶翼蛛后","晶簇掩体", Terrain.Crystal,1,0x39334c,0x584d72,0x795c98,0xea99eb,
                Monster.Moth,Monster.Spore,Monster.Beetle,Monster.Eye,Monster.Dancer),
            new Chapter(2,"沉钟水道","潮汐之眼","浅水减速", Terrain.Water,2,0x1c4058,0x375674,0x287790,0x62e5ff,
                Monster.Eye,Monster.Moth,Monster.Totem,Monster.Wisp),
            new Chapter(3,"余烬熔井","赤炉巨甲","周期喷火", Terrain.Heat,3,0x4c3131,0x6b4648,0x9e4933,0xff9957,
                Monster.Beetle,Monster.Totem,Monster.Wisp,Monster.Spore,Monster.Chime),
            new Chapter(4,"无声陵殿","守墓星使","石棺屏障", Terrain.Seal,4,0x393447,0x524e61,0x774563,0xff82af,
                Monster.Shade,Monster.Eye,Monster.Totem,Monster.Moth),
            new Chapter(5,"荆棘花园","裂蕊女王","周期尖刺", Terrain.Thorns,5,0x263f35,0x435557,0x477544,0xd1e969,
                Monster.Spore,Monster.Beetle,Monster.Moth,Monster.Shade,Monster.Dancer),
            new Chapter(6,"浮影裂谷","噬光之瞳","暗流减速", Terrain.Void,6,0x29264b,0x4b4276,0x554090,0x9f8aff,
                Monster.Shade,Monster.Totem,Monster.Wisp,Monster.Eye),
            new Chapter(7,"晨星圣塔","白昼裁决者","光柱轮转", Terrain.Light,7,0x414350,0x666777,0x907d44,0xffdc88,
                Monster.Totem,Monster.Eye,Monster.Moth,Monster.Beetle),
            new Chapter(8,"永夜深渊","长夜之王","深渊潮汐", Terrain.Shadow,8,0x342038,0x534058,0x813450,0xff607f,
                Monster.Shade,Monster.Beetle,Monster.Spore,Monster.Totem,Monster.Chime)
        };

        public void Validate()
        {
            void Check(bool ok,string message)
            {
                if (!ok) throw new InvalidOperationException("GameContent / "+message);
            }
            void Table<T>(T[] rows, Type ids, Func<T,int> id, Func<T,string> name) where T:class
            {
                int size=Enum.GetValues(ids).Length;
                Check(rows!=null && rows.Length==size,ids.Name+" 数量应为 "+size);
                for(int i=0;i<size;i++)
                    Check(rows[i]!=null && id(rows[i])==i && !string.IsNullOrWhiteSpace(name(rows[i])),
                        ids.Name+" #"+i+" 编号与位置不符或名称为空");
            }
            Table(Heroes,typeof(Hero),h=>h.Id,h=>h.Name);
            Table(Items,typeof(Relic),r=>r.Id,r=>r.Name);
            Table(Charms,typeof(Charm),c=>c.Id,c=>c.Name);
            Table(Monsters,typeof(Monster),m=>m.Id,m=>m.Name);
            Table(Regions,typeof(Region),r=>r.Id,r=>r.Name);
            bool Color(int c) => c>=0 && c<=0xffffff;
            foreach(var h in Heroes)
                Check(h.Hp>=1 && h.Hp<=24 && h.Speed>=30 && h.Speed<=250 && h.Damage>=1 &&
                    h.Damage<=100 && h.Delay>=.085f && h.Delay<=3 && h.Bombs>=0 && h.Bombs<=99 &&
                    Color(h.Color) && Enum.IsDefined(typeof(Charm),h.Active) &&
                    !string.IsNullOrWhiteSpace(h.Trait),h.Name+" 人物属性或法器无效");
            foreach(var m in Monsters)
                Check(m.Hp>0 && m.Hp<=5000 && m.Growth>=0 && m.Growth<=1000 &&
                    m.Speed>=0 && m.Speed<=300 && m.SpeedGrowth>=0 && m.SpeedGrowth<=50 &&
                    (m.Id!=(int)Monster.Totem || m.Speed+m.SpeedGrowth==0),m.Name+" 敌人属性无效");
            int[] caps={25,75,4,4,50,400,10,10,10,100,3,5,80,10,10,10,5,25,4,50,30,25,25,25,25,25,25,4,4,30,5,25,25,25,200,10,10,5,2,5,5,30,10,5,25,5,60,25,25,10};
            void Item(ItemInfo x,float cap,bool fractional)
            {
                Check(!string.IsNullOrEmpty(x.Description) && x.Description.Contains("{n}") && Color(x.Color) &&
                    x.Quality>=0 && x.Quality<=3 && x.Weight>0 && x.Weight<=1000 &&
                    x.Power>=.01f && x.Power<=cap && (fractional || x.Power==(int)x.Power),
                    x.Name+" 品质 0–3、权重 1–1000，需保留 {n}，数值上限 "+cap+(fractional?"":"，仅整数"));
            }
            foreach(var r in Items) Item(r,caps[r.Id],r.Id==(int)Relic.Frost);
            foreach(var c in Charms) Item(c,c.Id==(int)Charm.Barrier?3:100,c.Id==(int)Charm.Gale || c.Id==(int)Charm.Aegis);
            foreach(var a in Regions)
                Check(a.Layout>=0 && a.Layout<9 && Enum.IsDefined(typeof(Terrain),a.Ground) &&
                    !string.IsNullOrWhiteSpace(a.Keeper) && !string.IsNullOrWhiteSpace(a.Feature) &&
                    Color(a.Tile) && Color(a.Stone) && Color(a.Moss) && Color(a.Accent) &&
                    a.Enemies!=null && a.Enemies.Length>0 && a.Enemies.All(e=>e>=Monster.Wisp && e!=Monster.Keeper && (int)e<Monsters.Length),
                    a.Name+" 地形、颜色、守卫或敌群无效");
            void Pool(Relic[] pool,int min,string name)
            {
                Check(pool!=null && pool.Length>=min && pool.All(r=>Enum.IsDefined(typeof(Relic),r)) &&
                    pool.Distinct().Count()==pool.Length,name+" 遗物池不足、编号无效或重复");
            }
            Pool(ShrinePool,2,"祭坛"); Pool(ShopPool,1,"商店"); Pool(SecretPool,1,"暗室");
            Check(ShrinePool.Concat(ShopPool).Concat(SecretPool).Distinct().Count()==Items.Length,"有遗物未配置来源");
        }
    }

    internal static class Catalog
    {
        public const int LastFloor=5;
        public static ContentData Data { get; private set; }=new ContentData();
        public static void Use(ContentData content)
        {
            if(content==null) throw new InvalidOperationException("Missing GameContent data.");
            content.Validate();
            Data=content;
        }
        public static HeroInfo[] Heroes => Data.Heroes;
        public static ItemInfo[] Items => Data.Items;
        public static ItemInfo[] Charms => Data.Charms;
        public static Chapter[] Regions => Data.Regions;
        public static EnemyInfo[] Monsters => Data.Monsters;
        public static Relic[] ShrinePool => Data.ShrinePool;
        public static Relic[] ShopPool => Data.ShopPool;
        public static Relic[] SecretPool => Data.SecretPool;

        public static int Draw(Random rng,Relic[] pool=null,int exclude=-1)
        {
            int total=0, n=pool?.Length ?? Charms.Length;
            int Index(int i) => pool==null ? i : (int)pool[i];
            var table=pool==null ? Charms : Items;
            for(int i=0;i<n;i++) if(Index(i)!=exclude) total+=table[Index(i)].DrawWeight;
            int ticket=rng.Next(total);
            for(int i=0;i<n;i++)
            {
                int id=Index(i);
                if(id!=exclude && (ticket-=table[id].DrawWeight)<0) return id;
            }
            throw new InvalidOperationException("Empty draw pool");
        }

        public static Region Route(int floor, int branch)
        {
            if (floor == 1) return Region.Cellar;
            if (floor < 2 || floor > LastFloor || branch < 0 || branch > 1)
                throw new ArgumentOutOfRangeException();
            return (Region)(2*floor - 3 + branch);
        }
    }
}
