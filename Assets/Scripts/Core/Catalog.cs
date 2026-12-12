using System;

namespace DesktopRogue
{
    internal enum Hero { Lantern, Falcon, Bulwark, Oracle }
    internal enum Charm { Bloom, Gale, Aegis, Nova }
    internal enum Relic { Ruby, Feather, Moons, Wick, Bell, Magnet, Needle, Prism, Frost, Furnace, Coin, Halo, Quill, Mercy }
    internal enum Region { Cellar, Grotto, Canal, Foundry, Crypt, Garden, Rift, Spire, Abyss }
    internal enum Terrain { Moss, Crystal, Water, Heat, Seal, Thorns, Void, Light, Shadow }

    internal sealed class HeroInfo
    {
        public readonly string Name, Trait;
        public readonly int Hp, Speed, Damage, Color;
        public readonly float Delay;
        public readonly Charm Active;
        public HeroInfo(string name, string trait, int hp, int speed, int damage, float delay, int color, Charm active)
        {
            Name=name; Trait=trait; Hp=hp; Speed=speed; Damage=damage; Delay=delay; Color=color; Active=active;
        }
    }

    internal sealed class ItemInfo
    {
        public readonly string Name, Effect;
        public readonly int Color;
        public ItemInfo(string name, string effect, int color)
        {
            Name=name; Effect=effect; Color=color;
        }
    }

    internal sealed class Chapter
    {
        public readonly string Name, Keeper, Feature;
        public readonly int Tile, Stone, Moss, Accent, Layout;
        public readonly Terrain Ground;
        public readonly Monster[] Enemies;
        public Chapter(string name, string keeper, string feature, Terrain ground, int layout,
            int tile, int stone, int moss, int accent, params Monster[] enemies)
        {
            Name=name; Keeper=keeper; Feature=feature; Ground=ground; Layout=layout;
            Tile=tile; Stone=stone; Moss=moss; Accent=accent; Enemies=enemies;
        }
    }

    internal static class Catalog
    {
        public const int LastFloor = 5;
        public static readonly HeroInfo[] Heroes = {
            new HeroInfo("守灯人","多带两枚震爆",6,110,2,.24f,0xffad42,Charm.Bloom),
            new HeroInfo("巡风客","疾行 · 双发散射",4,139,1,.19f,0x63eddb,Charm.Gale),
            new HeroInfo("铸甲师","重弹 · 天生穿透",8,90,4,.39f,0xff7757,Charm.Aegis),
            new HeroInfo("占星师","星弹微追踪",5,115,2,.26f,0xd199ff,Charm.Nova)
        };
        public static readonly ItemInfo[] Charms = {
            new ItemInfo("春露瓶","恢复 2 点生命",0x93ed8a),
            new ItemInfo("风息笛","清除敌弹，疾射 5 秒",0x68dbe7),
            new ItemInfo("铜镜","无敌 4 秒",0xffab5e),
            new ItemInfo("星盘","全场敌人受 12 伤害",0xcf96ff)
        };
        public static readonly ItemInfo[] Items = {
            new ItemInfo("赤玉","伤害 +1",0xff655b),
            new ItemInfo("燕羽","射击间隔 -20%",0x75e2ff),
            new ItemInfo("双月","侧弹 +1",0xc38aff),
            new ItemInfo("灯芯","生命上限 +1，回满",0xff9d43),
            new ItemInfo("风铃","移速 +15",0x8bff89),
            new ItemInfo("磁石","吸金币范围 +75",0xffd582),
            new ItemInfo("银梭","穿透目标 +1",0xb3e3eb),
            new ItemInfo("棱晶","撞墙反弹 +1",0x79c4ff),
            new ItemInfo("霜露","命中减速时间 +0.6 秒",0x6bfff9),
            new ItemInfo("炽核","震爆伤害 +6，补 2 枚",0xf78050),
            new ItemInfo("金穗","战斗室额外掉 1 金",0xffcc53),
            new ItemInfo("月环","每层护盾 +1，立即生效",0xa4afff),
            new ItemInfo("墨翎","弹速 +40",0xf299d9),
            new ItemInfo("苔芽","击败守卫额外回血 +1",0x84df75)
        };

        public static readonly Relic[] ShrinePool = {
            Relic.Ruby, Relic.Feather, Relic.Moons, Relic.Wick, Relic.Needle,
            Relic.Prism, Relic.Frost, Relic.Halo, Relic.Quill, Relic.Bell
        };
        public static readonly Relic[] ShopPool = {
            Relic.Ruby, Relic.Magnet, Relic.Bell, Relic.Coin, Relic.Furnace,
            Relic.Mercy, Relic.Feather, Relic.Wick, Relic.Quill, Relic.Halo
        };
        public static readonly Relic[] SecretPool = {
            Relic.Moons, Relic.Prism, Relic.Needle, Relic.Halo, Relic.Furnace, Relic.Frost
        };

        // Index 0 opens every run. The next four pairs are independent choices.
        public static readonly Chapter[] Regions = {
            new Chapter("苔灯地窖","苔冠守卫","苔藓石阵", Terrain.Moss,0,0x294146,0x45576a,0x367458,0x83c871,
                Monster.Wisp,Monster.Eye,Monster.Beetle),
            new Chapter("紫晶洞窟","晶翼蛛后","晶簇掩体", Terrain.Crystal,1,0x39334c,0x584d72,0x795c98,0xea99eb,
                Monster.Moth,Monster.Spore,Monster.Beetle,Monster.Eye),
            new Chapter("沉钟水道","潮汐之眼","浅水减速", Terrain.Water,2,0x1c4058,0x375674,0x287790,0x62e5ff,
                Monster.Eye,Monster.Moth,Monster.Totem,Monster.Wisp),
            new Chapter("余烬熔井","赤炉巨甲","周期喷火", Terrain.Heat,3,0x4c3131,0x6b4648,0x9e4933,0xff9957,
                Monster.Beetle,Monster.Totem,Monster.Wisp,Monster.Spore),
            new Chapter("无声陵殿","守墓星使","石棺屏障", Terrain.Seal,4,0x393447,0x524e61,0x774563,0xff82af,
                Monster.Shade,Monster.Eye,Monster.Totem,Monster.Moth),
            new Chapter("荆棘花园","裂蕊女王","周期尖刺", Terrain.Thorns,5,0x263f35,0x435557,0x477544,0xd1e969,
                Monster.Spore,Monster.Beetle,Monster.Moth,Monster.Shade),
            new Chapter("浮影裂谷","噬光之瞳","暗流减速", Terrain.Void,6,0x29264b,0x4b4276,0x554090,0x9f8aff,
                Monster.Shade,Monster.Totem,Monster.Wisp,Monster.Eye),
            new Chapter("晨星圣塔","白昼裁决者","光柱轮转", Terrain.Light,7,0x414350,0x666777,0x907d44,0xffdc88,
                Monster.Totem,Monster.Eye,Monster.Moth,Monster.Beetle),
            new Chapter("永夜深渊","长夜之王","深渊潮汐", Terrain.Shadow,8,0x342038,0x534058,0x813450,0xff607f,
                Monster.Shade,Monster.Beetle,Monster.Spore,Monster.Totem)
        };

        public static Region Route(int floor, int branch)
        {
            if (floor == 1) return Region.Cellar;
            if (floor < 2 || floor > LastFloor || branch < 0 || branch > 1)
                throw new ArgumentOutOfRangeException();
            return (Region)(2*floor - 3 + branch);
        }
    }
}
