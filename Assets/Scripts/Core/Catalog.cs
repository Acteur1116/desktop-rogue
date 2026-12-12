using System;
using System.Linq;

namespace DesktopRogue
{
    internal enum Hero { Lantern = 0, Falcon = 1, Bulwark = 2, Oracle = 3 }
    internal enum Charm { Bloom = 0, Gale = 1, Aegis = 2, Nova = 3 }
    internal enum Relic { Ruby = 0, Feather = 1, Moons = 2, Wick = 3, Bell = 4, Magnet = 5, Needle = 6, Prism = 7, Frost = 8, Furnace = 9, Coin = 10, Halo = 11, Quill = 12, Mercy = 13 }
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
        public string Effect => Description.Replace("{n}",Power.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture));
        public int Color;
        public ItemInfo(int id, float power, string name, string effect, int color)
        {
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
            new EnemyInfo(6,"幽影",5,1,43), new EnemyInfo(7,"守卫",44,24,19,3)
        };
        public HeroInfo[] Heroes = {
            new HeroInfo(0,"守灯人","多带两枚震爆",6,110,2,.24f,0xffad42,Charm.Bloom),
            new HeroInfo(1,"巡风客","疾行 · 双发散射",4,139,1,.19f,0x63eddb,Charm.Gale),
            new HeroInfo(2,"铸甲师","重弹 · 天生穿透",8,90,4,.39f,0xff7757,Charm.Aegis),
            new HeroInfo(3,"占星师","星弹微追踪",5,115,2,.26f,0xd199ff,Charm.Nova)
        };
        public ItemInfo[] Charms = {
            new ItemInfo(0,2f,"春露瓶","恢复 {n} 点生命",0x93ed8a),
            new ItemInfo(1,5f,"风息笛","清除敌弹，疾射 {n} 秒",0x68dbe7),
            new ItemInfo(2,4f,"铜镜","无敌 {n} 秒",0xffab5e),
            new ItemInfo(3,12f,"星盘","全场敌人受 {n} 伤害",0xcf96ff)
        };
        public ItemInfo[] Items = {
            new ItemInfo(0,1f,"赤玉","伤害 +{n}",0xff655b),
            new ItemInfo(1,20f,"燕羽","射击间隔 -{n}%",0x75e2ff),
            new ItemInfo(2,1f,"双月","侧弹 +{n}",0xc38aff),
            new ItemInfo(3,1f,"灯芯","生命上限 +{n}，回满",0xff9d43),
            new ItemInfo(4,15f,"风铃","移速 +{n}",0x8bff89),
            new ItemInfo(5,75f,"磁石","吸金币范围 +{n}",0xffd582),
            new ItemInfo(6,1f,"银梭","穿透目标 +{n}",0xb3e3eb),
            new ItemInfo(7,1f,"棱晶","撞墙反弹 +{n}",0x79c4ff),
            new ItemInfo(8,0.6f,"霜露","命中减速时间 +{n} 秒",0x6bfff9),
            new ItemInfo(9,6f,"炽核","震爆伤害 +{n}，补 2 枚",0xf78050),
            new ItemInfo(10,1f,"金穗","战斗室额外掉 {n} 金",0xffcc53),
            new ItemInfo(11,1f,"月环","每层护盾 +{n}，立即生效",0xa4afff),
            new ItemInfo(12,40f,"墨翎","弹速 +{n}",0xf299d9),
            new ItemInfo(13,1f,"苔芽","击败守卫额外回血 +{n}",0x84df75)
        };

        public Relic[] ShrinePool = {
            Relic.Ruby, Relic.Feather, Relic.Moons, Relic.Wick, Relic.Needle,
            Relic.Prism, Relic.Frost, Relic.Halo, Relic.Quill, Relic.Bell
        };
        public Relic[] ShopPool = {
            Relic.Ruby, Relic.Magnet, Relic.Bell, Relic.Coin, Relic.Furnace,
            Relic.Mercy, Relic.Feather, Relic.Wick, Relic.Quill, Relic.Halo
        };
        public Relic[] SecretPool = {
            Relic.Moons, Relic.Prism, Relic.Needle, Relic.Halo, Relic.Furnace, Relic.Frost
        };

        // Index 0 opens every run. The next four pairs are independent choices.
        public Chapter[] Regions = {
            new Chapter(0,"苔灯地窖","苔冠守卫","苔藓石阵", Terrain.Moss,0,0x294146,0x45576a,0x367458,0x83c871,
                Monster.Wisp,Monster.Eye,Monster.Beetle),
            new Chapter(1,"紫晶洞窟","晶翼蛛后","晶簇掩体", Terrain.Crystal,1,0x39334c,0x584d72,0x795c98,0xea99eb,
                Monster.Moth,Monster.Spore,Monster.Beetle,Monster.Eye),
            new Chapter(2,"沉钟水道","潮汐之眼","浅水减速", Terrain.Water,2,0x1c4058,0x375674,0x287790,0x62e5ff,
                Monster.Eye,Monster.Moth,Monster.Totem,Monster.Wisp),
            new Chapter(3,"余烬熔井","赤炉巨甲","周期喷火", Terrain.Heat,3,0x4c3131,0x6b4648,0x9e4933,0xff9957,
                Monster.Beetle,Monster.Totem,Monster.Wisp,Monster.Spore),
            new Chapter(4,"无声陵殿","守墓星使","石棺屏障", Terrain.Seal,4,0x393447,0x524e61,0x774563,0xff82af,
                Monster.Shade,Monster.Eye,Monster.Totem,Monster.Moth),
            new Chapter(5,"荆棘花园","裂蕊女王","周期尖刺", Terrain.Thorns,5,0x263f35,0x435557,0x477544,0xd1e969,
                Monster.Spore,Monster.Beetle,Monster.Moth,Monster.Shade),
            new Chapter(6,"浮影裂谷","噬光之瞳","暗流减速", Terrain.Void,6,0x29264b,0x4b4276,0x554090,0x9f8aff,
                Monster.Shade,Monster.Totem,Monster.Wisp,Monster.Eye),
            new Chapter(7,"晨星圣塔","白昼裁决者","光柱轮转", Terrain.Light,7,0x414350,0x666777,0x907d44,0xffdc88,
                Monster.Totem,Monster.Eye,Monster.Moth,Monster.Beetle),
            new Chapter(8,"永夜深渊","长夜之王","深渊潮汐", Terrain.Shadow,8,0x342038,0x534058,0x813450,0xff607f,
                Monster.Shade,Monster.Beetle,Monster.Spore,Monster.Totem)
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
            int[] caps={25,75,4,4,50,400,10,10,10,100,3,5,80,10};
            void Item(ItemInfo x,float cap,bool fractional)
            {
                Check(!string.IsNullOrEmpty(x.Description) && x.Description.Contains("{n}") && Color(x.Color) &&
                    x.Power>=.01f && x.Power<=cap && (fractional || x.Power==(int)x.Power),
                    x.Name+" 需保留 {n}，数值上限 "+cap+(fractional?"":"，仅整数"));
            }
            foreach(var r in Items) Item(r,caps[r.Id],r.Id==(int)Relic.Frost);
            foreach(var c in Charms) Item(c,100,c.Id==(int)Charm.Gale || c.Id==(int)Charm.Aegis);
            foreach(var a in Regions)
                Check(a.Layout>=0 && a.Layout<9 && Enum.IsDefined(typeof(Terrain),a.Ground) &&
                    !string.IsNullOrWhiteSpace(a.Keeper) && !string.IsNullOrWhiteSpace(a.Feature) &&
                    Color(a.Tile) && Color(a.Stone) && Color(a.Moss) && Color(a.Accent) &&
                    a.Enemies!=null && a.Enemies.Length>0 && a.Enemies.All(e=>e>=Monster.Wisp && e<Monster.Keeper),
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

        public static Region Route(int floor, int branch)
        {
            if (floor == 1) return Region.Cellar;
            if (floor < 2 || floor > LastFloor || branch < 0 || branch > 1)
                throw new ArgumentOutOfRangeException();
            return (Region)(2*floor - 3 + branch);
        }
    }
}
