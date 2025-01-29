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

        public MonsterData(string monsterName, int count)
        {
            this.monsterName = monsterName;
            this.count = count;
        }
        public void SetUnlocked(bool isUnlocked) => this.isUnlocked = isUnlocked;
        public void SetCount(int count) => this.count = count;
        public void AddCount(int count) => this.count += count;
        public void RemoveCount(int count) => this.count -= count;
    }
}