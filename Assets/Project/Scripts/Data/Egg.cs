using UnityEngine;

namespace Game.Data
{
    [System.Serializable]
    public class Egg
    {
        [SerializeField] EggPresetSO preset;
        [SerializeField] int upgradeSlots;
        [SerializeField] int monsterAmount;
        [SerializeField] int size;
        public string Name => Preset.name;
        public EggPresetSO Preset => preset;
        public int UpgradeSlots => upgradeSlots;
        public int MonsterAmount => monsterAmount;
        public int Size => size;
        public RaritySO Rarity => preset.Rarity;
        public int MinTime => preset.MinTime;
        public GameObject Prefab => preset?.Prefab ?? fallbackPrefab;

        [SerializeField] GameObject fallbackPrefab;

        public void SetPreset(EggPresetSO preset) => this.preset = preset;
        public void SetUpgradeSlots(int upgradeSlots) => this.upgradeSlots = upgradeSlots;
        public void SetMonsterAmount(int count) => this.monsterAmount = count;
        public void SetSize(int size) => this.size = size;
        public void AddMonsterCount(int addAmount) => this.monsterAmount += addAmount;
        public void AddSize() => size++;
    }
}
