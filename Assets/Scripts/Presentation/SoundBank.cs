using System;
using UnityEngine;

namespace DesktopRogue
{
    [Flags]
    internal enum Cue
    {
        None=0, Shot=1, Hit=2, Hurt=4, Blast=8, Warning=16, Coin=32, Supply=64,
        Relic=128, Sale=256, Charm=512, Door=1024, Clear=2048, Secret=4096,
        Boss=8192, Keeper=16384, Win=32768, Loss=65536, Unlock=131072, Menu=262144
    }

    // Bake short mono clips once. A damped overtone gives the pickups a bell-like attack.
    internal static class Synth
    {
        public const int Rate=44100;
        // Chapter one keeps its original motif. Later chapters extend the phrase
        // with a quieter response, a new tonal centre and a different tempo.
        public static int Track(Game game) =>
            game==null || game.State==Phase.Select ? 0 :
            game.Here.Kind==RoomKind.Boss && !game.Here.Clear ? 2 :
            game.Floor==1 ? 1 : game.Floor+1;

        // 16 eighth notes. The bass and bell voices both reach zero at the seam.
        public static float[] Score(int theme)
        {
            int[] line=theme==0 ? new[]{0,7,12,14,15,14,7,3,5,12,15,19,17,15,10,7} :
                theme==1 ? new[]{0,7,3,10,0,7,14,10,-2,5,10,12,-5,2,7,5} :
                new[]{0,0,7,1,0,12,10,7,3,3,10,5,1,8,7,1};
            if(theme>=3)
            {
                line=theme switch {
                    3=>new[]{0,3,7,12,10,7,3,2,-5,2,7,10,9,5,2,7},
                    4=>new[]{0,0,7,0,1,8,1,7,-2,5,10,5,3,1,0,-5},
                    5=>new[]{0,4,7,11,14,11,7,4,-3,4,9,12,11,9,4,2},
                    _=>new[]{0,7,12,19,17,12,10,7,-2,5,10,17,15,10,7,3}
                };
                Array.Resize(ref line,32);
                for(int i=0;i<16;i++) line[16+i]=line[i]+(i%4==3?5:-5);
            }
            int hop=Rate*(theme switch {0=>36,1=>30,2=>21,3=>34,4=>25,5=>32,_=>28})/100;
            int root=theme switch {3=>196,4=>165,5=>247,6=>262,_=>220};
            var pcm=new float[line.Length*hop];
            var wave=new double[4096];
            for(int i=0;i<wave.Length;i++) wave[i]=Math.Sin(i*Math.PI/2048);
            for(int n=0;n<line.Length;n++)
            {
                double bell=root*Math.Pow(2,line[n]/12.0)*4096/Rate;
                double bass=root*.5*Math.Pow(2,line[n/4*4]/12.0)*4096/Rate;
                for(int j=0;j<hop;j++)
                {
                    double t=(double)j/(hop-1);
                    double low=(n%4+t)*.25;
                    double env=Math.Min(1,t*32)*(1-t)*(1-t);
                    double pad=Math.Min(1,low*15)*Math.Min(1,(1-low)*9);
                    double lead=wave[(int)(j*bell)&4095]+.24*wave[(int)(j*bell*2)&4095];
                    double pulse=wave[(int)((n%4*hop+j)*bass)&4095];
                    pcm[n*hop+j]=(float)((n>=16?.15:.21)*env*lead+.15*pad*pulse);
                }
            }
            return pcm;
        }

        public static float[] Render(Cue cue)
        {
            switch(cue)
            {
                case Cue.Shot: return Sweep(620,190,.074,.16,.03);
                case Cue.Hit: return Sweep(255,105,.059,.19,.38);
                case Cue.Hurt: return Sweep(260,68,.28,.48,.21);
                case Cue.Blast: return Sweep(145,32,.46,.58,.60);
                case Cue.Warning: return Sweep(355,935,.32,.32,.02);
                case Cue.Coin: return Notes(.059,988,1319);
                case Cue.Supply: return Notes(.078,392,587);
                case Cue.Relic: return Notes(.078,659,988,1319);
                case Cue.Sale: return Notes(.064,988,784,1175);
                case Cue.Charm: return Notes(.05,523,659,784,1047);
                case Cue.Door: return Sweep(178,83,.13,.24,.22);
                case Cue.Clear: return Notes(.09,440,659,880);
                case Cue.Secret: return Notes(.095,330,494,587,988);
                case Cue.Boss: return Notes(.17,147,139,110);
                case Cue.Keeper: return Notes(.125,294,440,587,740);
                case Cue.Win: return Notes(.145,392,494,587,784,988,1175,1568);
                case Cue.Loss: return Notes(.21,330,294,220,165);
                case Cue.Unlock: return Notes(.104,659,880,988,1319,1760);
                case Cue.Menu: return Notes(.05,740);
                default: throw new ArgumentOutOfRangeException(nameof(cue));
            }
        }

        static float[] Sweep(double start, double end, double duration, double gain, double noise)
        {
            var samples=new float[(int)(duration*Rate)];
            var random=new System.Random(703);
            double phase=0;
            for(int i=0;i<samples.Length;i++)
            {
                double u=i/(samples.Length-1.0);
                phase+=2*Math.PI*(start+(end-start)*u)/Rate;
                double envelope=Math.Min(i/100.0,1)*(1-u)*(1-u);
                samples[i]=(float)(envelope*gain*((1-noise)*Math.Sin(phase)+noise*(random.NextDouble()*2-1)));
            }
            return samples;
        }

        static float[] Notes(double interval, params int[] notes)
        {
            int hop=(int)(Rate*interval), tail=(int)(Rate*(interval+.23));
            var samples=new float[hop*(notes.Length-1)+tail];
            for(int n=0;n<notes.Length;n++)
            for(int i=0;i<tail;i++)
            {
                double t=(double)i/Rate, a=2*Math.PI*notes[n]*t;
                double envelope=Math.Min(1,i/125.0)*Math.Exp(-t*13)*Math.Min(1,(tail-1-i)/300.0);
                samples[n*hop+i]+=(float)(.25*envelope*(Math.Sin(a)+.28*Math.Sin(2.01*a)));
            }
            return samples;
        }
    }

    internal sealed class SoundBank : IDisposable
    {
        readonly AudioSource source, music;
        readonly AudioClip[] themes=new AudioClip[Catalog.LastFloor+2];
        int current=-1;
        readonly AudioClip[] clips=new AudioClip[19];
        readonly float[] ready=new float[19];

        public SoundBank(GameObject owner)
        {
            music=owner.AddComponent<AudioSource>();
            music.loop=true;
            music.playOnAwake=false;
            music.volume=0;
            source=owner.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.spatialBlend=0;
            for(int i=0;i<clips.Length;i++)
            {
                var cue=(Cue)(1<<i);
                var samples=Synth.Render(cue);
                clips[i]=AudioClip.Create(cue.ToString(),samples.Length,1,Synth.Rate,false);
                clips[i].SetData(samples,0);
            }
        }

        public void Mix(Game game,int level,bool muted,float dt)
        {
            int target=Synth.Track(game);
            music.mute=muted || level==0;
            float gain=level*(game?.State==Phase.Paused || game?.State==Phase.Atlas?.013f:.042f);
            music.volume=Mathf.MoveTowards(music.volume,current==target?gain:0,dt*.85f);
            if(target==current || music.volume>0) return;
            if(!themes[target])
            {
                var samples=Synth.Score(target);
                themes[target]=AudioClip.Create("Ember "+target,samples.Length,1,Synth.Rate,false);
                themes[target].SetData(samples,0);
            }
            current=target;
            music.clip=themes[target];
            music.Play();
        }

        public void Volume(int level,bool muted)
        {
            source.volume=level/10f;
            source.mute=muted;
        }

        public void Stop()
        {
            source.Stop();
            Array.Clear(ready,0,ready.Length);
        }

        public void Play(Cue events)
        {
            if (events==Cue.None || source.mute || source.volume<=0) return;
            if ((events & (Cue.Win|Cue.Loss))!=0)
            {
                Stop();
                events &= Cue.Win|Cue.Loss;
            }
            else if ((events & Cue.Unlock)!=0) events &= ~(Cue.Clear|Cue.Keeper|Cue.Secret);
            for(int i=0;i<clips.Length;i++)
            {
                var cue=(Cue)(1<<i);
                if ((events & cue)==0 || Time.unscaledTime<ready[i]) continue;
                ready[i]=Time.unscaledTime+(cue==Cue.Shot ? .065f : .085f);
                source.PlayOneShot(clips[i],cue==Cue.Shot?.58f:cue==Cue.Hit?.65f:1f);
            }
        }

        public void Dispose()
        {
            if(music) UnityEngine.Object.Destroy(music);
            foreach(var theme in themes) if(theme) UnityEngine.Object.Destroy(theme);
            if(source) UnityEngine.Object.Destroy(source);
            foreach(var clip in clips) if(clip) UnityEngine.Object.Destroy(clip);
        }
    }
}
