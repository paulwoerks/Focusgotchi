using UnityEngine;

namespace Game.Data
{
    [System.Serializable]
    public class Monster
    {
        [SerializeField] MonsterPresetSO type;
        [SerializeField] private MonsterData monsterData;
        public MonsterPresetSO Info => type;
        public int Count => monsterData.Count;
        public MonsterData Data => monsterData;

        public Monster(MonsterPresetSO type, int amount = 1)
        {
            this.type = type;
            monsterData = new(type.UDID, amount);
        }

        public void Add(int amount) => monsterData.AddCount(amount);
    }
}
