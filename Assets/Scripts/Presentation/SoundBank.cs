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
        readonly AudioSource source;
        readonly AudioClip[] clips=new AudioClip[19];
        readonly float[] ready=new float[19];

        public SoundBank(GameObject owner)
        {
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
                source.PlayOneShot(clips[i]);
            }
        }

        public void Dispose()
        {
            if(source) UnityEngine.Object.Destroy(source);
            foreach(var clip in clips) if(clip) UnityEngine.Object.Destroy(clip);
        }
    }
}
