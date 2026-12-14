using System.IO;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace DesktopRogue
{
    // Configure only new source files. Repainting an existing PNG keeps its GUID and slice IDs.
    internal sealed class ArtImporter : AssetPostprocessor
    {
        static readonly string[] Directions={"Down","DownRight","Right","UpRight","Up"};
        static readonly string[] Moves={"Idle","Walk","Cast","WalkCast","Hurt"};
        static readonly string[] Tiles={"FloorA","FloorB","FloorC","FloorD","Wall","Rock","Arch","Pier","PlantA","PlantB","VineA","VineB"};

        void OnPreprocessTexture()
        {
            const string root="Assets/Art/";
            if(!assetPath.StartsWith(root) || !assetPath.EndsWith(".png") || !assetImporter.importSettingsMissing) return;
            var t=(TextureImporter)assetImporter;
            t.textureType=TextureImporterType.Sprite;
            t.spriteImportMode=SpriteImportMode.Single;
            t.spritePixelsPerUnit=300;
            t.mipmapEnabled=false;
            t.alphaIsTransparency=true;
            t.isReadable=true;
            t.filterMode=FilterMode.Bilinear;
            t.wrapMode=TextureWrapMode.Clamp;
            t.npotScale=TextureImporterNPOTScale.None;
            t.maxTextureSize=4096;
            t.textureCompression=TextureImporterCompression.Uncompressed;
            var settings=t.GetDefaultPlatformTextureSettings();
            settings.format=TextureImporterFormat.RGBA32;
            t.SetPlatformTextureSettings(settings);
            var path=assetPath.Substring(root.Length);
            var name=Path.GetFileNameWithoutExtension(path);
            if(path.StartsWith("UI/"))
            {
                t.spritePixelsPerUnit=100;
                if(name=="Copper" || name=="Slate") t.spriteBorder=Vector4.one*23;
            }
            int cols=1,rows=1;
            if(path.StartsWith("Characters/") && !path.Contains("/Portraits/")) { cols=20; rows=5; }
            if(path.StartsWith("Enemies/")) { cols=4; rows=2; }
            if(path.StartsWith("Bosses/")) { cols=4; rows=4; }
            if(path.StartsWith("Environment/Regions/")) { cols=4; rows=3; }
            if(cols==1) return;

            t.GetSourceTextureWidthAndHeight(out int width,out int height);
            int w=width/cols,h=height/rows;
            t.spriteImportMode=SpriteImportMode.Multiple;
            var factory=new SpriteDataProviderFactories();
            factory.Init();
            var provider=factory.GetSpriteEditorDataProviderFromObject(t);
            provider.InitSpriteEditorDataProvider();
            var slices=new SpriteRect[cols*rows];
            var names=new SpriteNameFileIdPair[slices.Length];
            for(int j=0;j<rows;j++)
            for(int i=0;i<cols;i++)
            {
                string label=cols==20?Directions[j]+"_"+Moves[i/4]+"_"+i%4:
                    rows==3?Tiles[j*cols+i]:
                    (rows==4 && j%2==1?"Phase2_":"")+(j>=rows/2?"Hit_":"Idle_")+i;
                var pivot=cols==20?new Vector2(.5f,17f/44):new Vector2(.5f,.5f);
                var id=GUID.Generate();
                names[j*cols+i]=new SpriteNameFileIdPair(name+"_"+label,id);
                slices[j*cols+i]=new SpriteRect{
                    spriteID=id,
                    name=name+"_"+label,rect=new Rect(i*w,(rows-1-j)*h,w,h),
                    alignment=SpriteAlignment.Custom,pivot=pivot
                };
            }
            provider.SetSpriteRects(slices);
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(names);
            provider.Apply();
        }
    }
}
