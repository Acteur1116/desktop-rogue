using System;
using UnityEngine;

namespace DesktopRogue
{
    // References are serialized by Unity GUID. Moving a PNG with its .meta keeps the binding.
    public sealed class ArtLibrary : ScriptableObject
    {
        static ArtLibrary current;
        internal static ArtLibrary Current
        {
            get
            {
                if(!current) current=Resources.Load<ArtLibrary>("ArtLibrary");
                if(!current) throw new InvalidOperationException("Missing Resources/ArtLibrary.asset");
                return current;
            }
        }

        [Header("Characters and creatures")]
        public FrameTimings timings;
        public Texture2D[] heroes,portraits,enemies,bosses;
        [Header("Inventory")]
        public Texture2D[] relics,charms;
        [Header("Dungeon")]
        public Texture2D[] regions,chests;
        public Texture2D jar,crate,lamp;
        [Header("Interface")]
        public Texture2D moonrise,copper,slate,lantern,star;
        public Texture2D heart,emptyHeart,coin,bomb;
        [Header("Effects")]
        public Texture2D hostile,friendly,spark;
    }
}
