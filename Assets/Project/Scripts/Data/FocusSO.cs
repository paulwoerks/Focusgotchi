using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Focus")]
    public class FocusSO : ScriptableObject
    {
        [SerializeField] bool debug;

        [Header("Stats")]
        [SerializeField] EggPresetSO currentEgg = null;
        [SerializeField] int slots;
        public int Slots => slots;
        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnRaritySet;
        [SerializeField] IntEventSO OnSlotsSet;

        public EggPresetSO Egg => currentEgg;

        public void SetEgg(EggPresetSO newEgg)
        {
            if (currentEgg == newEgg) return;
            currentEgg = newEgg;

            if (currentEgg == null) return;

            if (debug) Debug.Log($"Set Egg: {currentEgg.name}");

            OnRaritySet?.Invoke(currentEgg.RarityPreset.name.ToString());
        }

        public void SetSlots(int slots)
        {
            if (Slots.Equals(slots)) return;
            this.slots = slots;
            OnSlotsSet?.Invoke(slots);
            if (debug) Debug.Log($"Set Slots: {slots}");
        }
    }
}
