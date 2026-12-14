using System;

namespace DesktopRogue
{
    internal sealed partial class Game
    {
        // Use the existing room clock and attack counter so pausing and saving need no new timers.
        V Stalk(Enemy e,V dir)
        {
            float side=(e.Pattern/3&1)==0?1:-1;
            float distance=(Player-e.Pos).Length;
            float wave=(float)Math.Sin(RoomTime*3);
            switch(Location)
            {
                case Region.Cellar:
                    // Sidestep between the opening volley and the locked charge.
                    if(e.Pattern%3==1) return dir.Turn(side*1.23f)*1.45f;
                    return dir.Turn(wave*.43f);
                case Region.Grotto:
                    if(Seals.Count>0 || e.Pattern%3==1 && e.Cooldown<.32f) return default;
                    return dir.Turn(side*(distance<95?1.95f:.72f));
                case Region.Canal:
                    return e.Cooldown<.4f?default:dir*(distance<84?-.6f:.9f);
                case Region.Foundry: return dir*(e.Cooldown<.36f?.28f:1);
                case Region.Crypt: return dir.Turn(1.15f*wave)*1.35f;
                case Region.Garden: return e.Cooldown<.5f?default:dir.Turn(side*.45f);
                case Region.Rift: return dir.Turn((float)Math.Sin(RoomTime*4)*1.14f)*1.2f;
                case Region.Spire: return dir.Turn(side*(distance<105?1.68f:.91f));
                case Region.Abyss: return dir.Turn(side*.64f);
                default:return dir;
            }
        }

        // The third beat still belongs to the floor marks and phase two retains its signature.
        bool BeastAttack(Enemy e,V dir,int pattern)
        {
            if(pattern%3==1 && (Location==Region.Cellar || Location==Region.Grotto))
            {
                bool mouse=Location==Region.Cellar;
                e.Velocity=dir*(mouse?(e.Ascended?165:138):(e.Ascended?213:193));
                e.Windup=mouse?.58f:.65f;
                e.Cooldown=Math.Max(e.Cooldown,e.Windup+.75f);
                Events|=Cue.Warning;
                return true;
            }
            if(pattern%3!=0) return false;
            switch(Location)
            {
                case Region.Cellar:
                    Fan(e.Pos,dir,2,.34f,80);
                    break;
                case Region.Grotto:
                    for(int i=0;i<4;i++)
                    {
                        V thread=dir.Turn(i*1.5707963f);
                        Shoot(e.Pos,thread,true,68);
                        Shoot(e.Pos,thread,true,109);
                    }
                    break;
                case Region.Canal:
                    Fan(e.Pos,dir,2,.44f,62);
                    Shoot(e.Pos,dir,true,126);
                    break;
                case Region.Foundry:
                    for(int s=-1;s<=1;s+=2) Fan(e.Pos,dir.Turn(s*.75f),1,.25f,78);
                    Shoot(e.Pos,dir,true,124);
                    break;
                case Region.Crypt:
                    for(int s=-1;s<=1;s+=2) Fan(e.Pos,dir.Turn(s*.69f),2,.21f,95);
                    break;
                case Region.Garden:
                    for(int s=-1;s<=1;s+=2)
                    {
                        V hook=Constrain(e.Pos+dir.Turn(s*1.57f)*23,4);
                        Fan(hook,(Player-hook).Unit,1,.24f,104);
                    }
                    break;
                case Region.Rift:
                    for(int i=-3;i<=3;i++) Shoot(e.Pos,dir.Turn(.29f*i),true,110-Math.Abs(i)*15);
                    break;
                case Region.Spire:
                    for(int i=0;i<6;i++) Fan(e.Pos,dir.Turn(1.0471976f*i+.25f*pattern),1,.085f,74);
                    break;
                case Region.Abyss:
                    for(int i=0;i<5;i++) Fan(e.Pos,dir.Turn(i*1.256637f),1,.16f,92);
                    break;
                default:return false;
            }
            return true;
        }
    }
}
