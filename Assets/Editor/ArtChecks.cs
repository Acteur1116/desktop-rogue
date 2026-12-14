using System;
using System.Linq;
using UnityEngine;
using UnityEditor;

namespace DesktopRogue
{
    internal static class ArtChecks
    {
        static void Require(bool ok,string detail)
        {
            if(!ok) throw new InvalidOperationException("Art check: "+detail);
        }

        [MenuItem("Ember Hollow/Check Art Library")]
        internal static void Run()
        {
            var a=ArtLibrary.Current;
            Require(a.timings && a.timings.walk.Length==6 && a.timings.walk.All(n=>n>0) &&
                a.timings.idle>0 && a.timings.enemies>0 && a.timings.bosses>0,"frame rates");
            int count=0;
            void Check(Texture2D[] images,int expected,int cols=1,int rows=1)
            {
                Require(images!=null && images.Length==expected,"texture count");
                foreach(var image in images)
                {
                    Require(image,"missing texture "+count);
                    string path=AssetDatabase.GetAssetPath(image);
                    Require(image.isReadable && image.format==TextureFormat.RGBA32,path+" must be readable RGBA32");
                    Require(image.width%cols==0 && image.height%rows==0,path+" grid");
                    Require(AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().Count()==cols*rows,path+" sprite count");
                    count++;
                }
            }
            Check(a.heroes,6,20,5);
            Check(a.portraits,6);
            Check(a.enemies,9,4,2);
            Check(a.bosses,15,4,4);
            Check(a.regions,9,4,3);
            Require(a.regions.All(t=>t.width==768 && t.height==576),"region crop dimensions");
            Check(a.relics,50);
            Check(a.charms,15);
            Check(a.chests,3);
            Check(new[]{a.jar,a.crate,a.lamp,a.copper,a.slate,a.lantern,a.star,a.moonrise,
                a.heart,a.emptyHeart,a.coin,a.bomb,a.friendly,a.hostile,a.spark},15);
            var game=new Game(1604){Intro=false, Invincible=0};
            game.Here=game.Rooms.Single(r=>r.Kind==RoomKind.Boss);
            game.Player=new V(116,216);
            var view=new PixelScene(PixelScene.PrintScale);
            view.Draw(game);
            var original=view.Frame.ToArray();
            var previous=a.bosses[0];
            try
            {
                a.bosses[0]=a.bosses[1];
                view.Draw(game);
                Require(!original.SequenceEqual(view.Frame),"boss substitution had no effect");
            }
            finally { a.bosses[0]=previous; }
            view.Draw(game);
            Require(original.SequenceEqual(view.Frame),"restored boss changed");
            var e=game.Here.Enemies.Single();
            e.Pattern=1; e.Cooldown=0;
            game.Tick(default,default,false);
            Require(e.Windup>0 && e.Dash==0 && e.Velocity.Length>0,"rat charge warning");
            V locked=e.Velocity;
            for(int tick=0;tick<25;tick++) game.Tick(new V(0,-1),default,false);
            Require(e.Windup>0 && (e.Velocity-locked).Squared==0,"rat retargeted");
            for(int tick=0;tick<15;tick++) game.Tick(default,default,false);
            Require(e.Dash>0,"rat did not charge");
            Debug.Log("PASS: "+count+" art bindings, sprite grids, live boss substitution and charge lock.");
        }
    }
}
