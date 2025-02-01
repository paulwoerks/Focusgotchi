using UnityEngine;

namespace Game.Data
{
    [System.Serializable]
    public class MonsterData
    {
        [SerializeField] private string monsterName;
        [SerializeField] private int count;
        [SerializeField] private bool isUnlocked;
        public string Name => monsterName;
        public int Count => count;
        public bool IsUnlocked => isUnlocked;

        public MonsterData(string monsterName, int count, bool isUnlocked)
        {
            this.monsterName = monsterName;
            this.count = count;
            this.isUnlocked = isUnlocked;
        }
    }
}