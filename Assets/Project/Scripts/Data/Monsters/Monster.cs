
using UnityEngine;

namespace Game.Data
{
    [System.Serializable]
    public class Monster
    {
        [SerializeField] private MonsterPresetSO preset;
        [SerializeField] private MonsterData monsterData;
        public MonsterPresetSO Info => preset;
        public int Count => monsterData.Count;
        public MonsterData Data => monsterData;
        public RaritySO Rarity => preset.Rarity;
        public string Name => preset.Name;
        public GameObject Prefab => preset.Visual;
        public string UDID => preset.UDID;

        public bool isUnlocked => monsterData.Count > 0;

        public Monster(MonsterPresetSO preset, int amount = 0)
        {
            this.preset = preset;
            monsterData = new(preset.UDID, amount);
        }
        public void SetCount(int count) => monsterData.SetCount(count);

        public void AddCount(int amount) => monsterData.AddCount(amount);
    }
}
