using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Focus")]
    public class EggSO : ScriptableObject
    {
        [SerializeField] bool debug;

        [Header("Stats")]
        [SerializeField] EggPresetSO eggType = null;
        [SerializeField] int upgradeSlots;
        public int UpgradeSlots => upgradeSlots;
        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnRaritySet;
        [SerializeField] IntEventSO OnUpgradeSlotsSet;

        public EggPresetSO EggType => eggType;

        public void SetType(EggPresetSO preset)
        {
            if (eggType == preset) return;
            eggType = preset;

            if (eggType == null) return;

            if (debug) Debug.Log($"Set Egg: {eggType.name}");

            OnRaritySet?.Invoke(eggType.RarityPreset.name.ToString());
        }

        public void SetUpgradeSlots(int count)
        {
            if (UpgradeSlots.Equals(count)) return;
            this.upgradeSlots = count;
            OnUpgradeSlotsSet?.Invoke(count);
            if (debug) Debug.Log($"Set Slots: {count}");
        }
    }
}
