using UnityEngine;

namespace DesktopRogue
{
    public sealed class GameContent : ScriptableObject
    {
        [SerializeField] internal ContentData data = new ContentData();

        internal static void Load()
        {
            var asset=Resources.Load<GameContent>("GameContent");
            if (!asset) throw new System.InvalidOperationException(
                "Missing Resources/GameContent.asset. Open Ember Hollow > Content Editor.");
            Catalog.Use(asset.data);
        }
    }
}
