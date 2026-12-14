using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace DesktopRogue
{
    internal sealed class Progress
    {
        public static readonly Relic[] Gifts={Relic.Bell,Relic.Magnet,Relic.Halo,Relic.Moons,Relic.Focus,Relic.Frost,Relic.Ember,Relic.Shock};
        public static readonly string[] Goals={"累计清空 3 间战斗室","首次进入暗室","首次击败守卫","首次通关第五章","首次完成两波试炼",
            "击败精英并清房","完成夜市交易","击败蚀月织王"};
        public int Badges;
        public int Trials, Clears, Secrets, Keepers, Wins, Losses;
        public int Volume=7, Gift=-1;
        public bool Muted;
        public byte[] Run;
        public string ResumeLabel="";
        public bool HasRun => Run!=null;
        public string GiftName => Gift<0 ? "不携带" : Catalog.Items[(int)Gifts[Gift]].Name;
        public string SoundLabel => Muted || Volume==0 ? "静音" : Volume*10+"%";

        public bool Unlocked(int i)
        {
            switch(i)
            {
                case 0: return Clears>=3;
                case 1: return Secrets>0;
                case 2: return Keepers>0;
                case 3: return Wins>0;
                case 4: return Trials>0;
                case 5: case 6: case 7: return (Badges & (1<<(i-5)))!=0;
                default: return false;
            }
        }

        public void Cycle(int direction)
        {
            do Gift=(Gift+1+direction+Gifts.Length+1)%(Gifts.Length+1)-1;
            while (Gift>=0 && !Unlocked(Gift));
        }

        public Game Begin(int seed,Hero hero)
        {
            var game=new Game(seed,hero);
            if(Unlocked(Gift))
            {
                game.Inventory[(int)Gifts[Gift]]=1;
                if(Gifts[Gift]==Relic.Halo) game.Shield=(int)Catalog.Items[(int)Relic.Halo].Power;
            }
            Capture(game);
            return game;
        }

        public void Capture(Game game)
        {
            Run=game.Snapshot();
            ResumeLabel=Describe(game);
        }

        static string Describe(Game g) => g.Stats.Name+"  ·  第 "+g.Floor+" 章  "+g.Area.Name;

        // Called once per completed simulation step, before another step can leave the room.
        public bool Observe(Game game,out string unlocked)
        {
            unlocked=null;
            if (!HasRun) return false;
            if (game.State==Phase.Lost)
            {
                Losses++;
                Run=null;
                ResumeLabel="";
                return true;
            }
            if (!game.Here.Clear) return false;
            const Cue changes=Cue.Door|Cue.Clear|Cue.Keeper|Cue.Sale|Cue.Relic|Cue.Coin|Cue.Supply|
                              Cue.Blast|Cue.Charm;
            var e=game.Events;
            if ((e & changes)==0) return false;
            int reward=-1;
            if ((e & Cue.Clear)!=0)
            {
                if(game.Here.Kind==RoomKind.Trial)
                {
                    if(++Trials==1) reward=4;
                }
                else if(game.Here.Kind==RoomKind.Battle && ++Clears==3) reward=0;
            }
            int badge=game.Here.Kind==RoomKind.Eclipse && (e&Cue.Clear)!=0?7:
                game.Here.Kind==RoomKind.Bazaar && (e&Cue.Supply)!=0?6:
                game.Here.Elite!=0 && (e&Cue.Clear)!=0?5:-1;
            if(badge>=0 && !Unlocked(badge))
            {
                Badges|=1<<(badge-5);
                if(reward<0) reward=badge;
            }
            if ((e & Cue.Door)!=0 && game.Here.Kind==RoomKind.Secret && Secrets==0)
            {
                Secrets=1;
                reward=1;
            }
            if ((e & Cue.Keeper)!=0 && ++Keepers==1) reward=2;
            if (game.State==Phase.Won)
            {
                if (++Wins==1) reward=3;
                Run=null;
                ResumeLabel="";
            }
            else Capture(game);
            if (reward>=0) unlocked=Catalog.Items[(int)Gifts[reward]].Name;
            return true;
        }
    }

    // A single transaction pairs progression with its checkpoint. Recovery never combines
    // an earlier run with later unlock totals. Unknown versions are left untouched.
    internal sealed class SaveStore
    {
        const int Version=11, Magic=0x45484c57, MaxSize=65536;
        readonly string path;
        bool recoveredWriting;
        public Progress Data { get; private set; } = new Progress();
        public string Notice { get; private set; } = "";
        public bool ReadOnly { get; private set; }

        public const int SlotCount=3;
        public bool Exists { get; private set; }

        public SaveStore(string folder,int slot=0)
        {
            if(slot<0 || slot>=SlotCount) throw new ArgumentOutOfRangeException(nameof(slot));
            path=Path.Combine(folder,slot==0?"journey.sav":"journey-"+(slot+1)+".sav");
            bool found=false;
            foreach(string file in new[]{path,path+".bak",path+".tmp",path+".writing"})
            {
                if(!File.Exists(file)) continue;
                found=Exists=true;
                try
                {
                    Data=Read(file);
                    recoveredWriting=file==path+".writing";
                    if(file!=path) Notice="已从备用存档恢复";
                    return;
                }
                catch(NotSupportedException)
                {
                    ReadOnly=true;
                    Notice="存档版本不兼容，本次不写入";
                    return;
                }
                catch(Exception ex) when(IsFileError(ex)) { }
            }
            if(found)
            {
                ReadOnly=true;
                Notice="存档无法读取，已保留原文件，本次不写入";
            }
        }

        static bool IsFileError(Exception ex) => ex is IOException || ex is UnauthorizedAccessException ||
            ex is InvalidDataException || ex is System.Security.SecurityException || ex is CryptographicException;

        static byte[] Encode(Progress p)
        {
            using var stream=new MemoryStream();
            using var w=new BinaryWriter(stream);
            w.Write(Magic); w.Write(Version);
            w.Write(p.Clears); w.Write(p.Secrets); w.Write(p.Keepers); w.Write(p.Wins); w.Write(p.Losses);
            w.Write(p.Volume); w.Write(p.Muted); w.Write(p.Gift);
            w.Write(p.Trials);
            w.Write(p.Badges);
            w.Write(p.Run?.Length ?? 0);
            if(p.HasRun) w.Write(p.Run);
            w.Flush();
            using var sha=SHA256.Create();
            w.Write(sha.ComputeHash(stream.ToArray()));
            w.Flush();
            return stream.ToArray();
        }

        static Progress Read(string file)
        {
            if(new FileInfo(file).Length>MaxSize) throw new InvalidDataException();
            var bytes=File.ReadAllBytes(file);
            using var r=new BinaryReader(new MemoryStream(bytes));
            if(r.ReadInt32()!=Magic) throw new InvalidDataException();
            int version=r.ReadInt32();
            if(version<1 || version>Version) throw new NotSupportedException();
            using var sha=SHA256.Create();
            int length=bytes.Length-32;
            if(length<8 || !sha.ComputeHash(bytes,0,length).SequenceEqual(bytes.Skip(length)))
                throw new InvalidDataException("Checksum mismatch.");
            var p=new Progress {
                Clears=r.ReadInt32(), Secrets=r.ReadInt32(), Keepers=r.ReadInt32(),
                Wins=r.ReadInt32(), Losses=r.ReadInt32(), Volume=r.ReadInt32(),
                Muted=r.ReadBoolean(), Gift=r.ReadInt32()
            };
            if(version>=4) p.Trials=r.ReadInt32();
            if(version>=10) p.Badges=r.ReadInt32();
            int count=r.ReadInt32();
            if (count!=length-r.BaseStream.Position || count<0 || p.Volume<0 || p.Volume>10 ||
                p.Badges<0 || p.Badges>7 || p.Trials<0 || p.Clears<0 || p.Wins<0 || p.Keepers<0 || p.Losses<0 || p.Secrets<0 ||
                (p.Gift!=-1 && !p.Unlocked(p.Gift))) throw new InvalidDataException("Invalid profile.");
            if(count>0)
            {
                var restored=Game.Restore(r.ReadBytes(count));
                p.Capture(restored);
            }
            return p;
        }

        static void Replace(string temp,string target)
        {
            if(File.Exists(target)) File.Replace(temp,target,null);
            else File.Move(temp,target);
        }

        public bool Save()
        {
            if (ReadOnly) return false;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                byte[] bytes=Encode(Data);
                string tmp=path+".tmp";
                string pending=path+".writing";
                if(recoveredWriting)
                {
                    Replace(pending,tmp);
                    recoveredWriting=false;
                }
                using (var f=new FileStream(pending,FileMode.Create,FileAccess.Write,FileShare.None))
                {
                    f.Write(bytes,0,bytes.Length);
                    f.Flush(true);
                }
                if (!File.ReadAllBytes(pending).SequenceEqual(bytes)) throw new IOException("Write mismatch.");
                // Preserve a recovered .tmp until its replacement is complete.
                Replace(pending,tmp);
                Replace(tmp,path);
                Exists=true;
                // Mirror the committed result so a damaged main file cannot revive a finished run.
                File.Copy(path,tmp,true);
                Replace(tmp,path+".bak");
                Notice="";
                return true;
            }
            catch(Exception ex) when(IsFileError(ex) || ex is NotSupportedException)
            {
                Notice="存档写入失败，进度暂存在内存中";
                return false;
            }
        }
    }
}
