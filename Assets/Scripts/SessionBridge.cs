using UnityEngine;

namespace DesktopRogue
{
    internal enum StartMode { Select, Continue }

    internal static class SessionBridge
    {
        static string Key => Application.isEditor ? "Ember.Editor.Slot" : "Ember.Player.Slot";
        public static int ActiveSlot => Mathf.Clamp(PlayerPrefs.GetInt(Key,0),0,SaveStore.SlotCount-1);
        static StartMode next;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => next=StartMode.Select;

        public static SaveStore[] OpenSlots()
        {
            string folder=System.IO.Path.Combine(Application.persistentDataPath,
                Application.isEditor ? "Editor" : "Player");
            var slots=new SaveStore[SaveStore.SlotCount];
            for(int i=0;i<slots.Length;i++) slots[i]=new SaveStore(folder,i);
            return slots;
        }

        public static void SelectSlot(int index)
        {
            if(index<0 || index>=SaveStore.SlotCount) throw new System.ArgumentOutOfRangeException(nameof(index));
            PlayerPrefs.SetInt(Key,index);
            PlayerPrefs.Save();
        }

        public static bool Allowed(SaveStore slot,StartMode mode) =>
            !slot.ReadOnly && (mode==StartMode.Select || slot.Data.HasRun);

        public static void Launch(StartMode mode,int index)
        {
            if(LoadingOverlay.Busy) return;
            SelectSlot(index);
            next=mode;
            LoadingOverlay.Travel("Main");
        }

        public static StartMode Consume()
        {
            var mode=next;
            Reset();
            return mode;
        }
    }
}
