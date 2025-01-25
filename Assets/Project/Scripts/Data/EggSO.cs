using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Eggs/Active Egg")]
    public class EggSO : ScriptableObject
    {
        [SerializeField] bool debug;

        [Header("Stats")]
        [SerializeField] EggPresetSO eggType = null;
        [SerializeField] int upgradeSlots;
        [SerializeField] int monsterCount;
        public int UpgradeSlots => upgradeSlots;
        public int MonsterCount => monsterCount;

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

            OnRaritySet?.Invoke(eggType.Rarity.name.ToString());
        }

        public void SetUpgradeSlots(int upgradeSlots)
        {
            if (UpgradeSlots.Equals(upgradeSlots)) return;
            this.upgradeSlots = upgradeSlots;
            OnUpgradeSlotsSet?.Invoke(upgradeSlots);
            if (debug) Debug.Log($"Set Slots: {upgradeSlots}");
        }

        public void SetMonsterCount(int count) => monsterCount = count;

        public void AddMonsterCount(int addAmount) => monsterCount += addAmount;
    }
}
