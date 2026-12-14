using UnityEngine;

namespace DesktopRogue
{
    public sealed class FrameTimings : ScriptableObject
    {
        [Min(1)] public int idle=4;
        [Min(1)] public int enemies=8;
        [Min(1)] public int bosses=8;
        [Tooltip("Lantern, Falcon, Bulwark, Oracle, Frost, Weaver")]
        public int[] walk={9,13,7,8,10,11};
    }
}
