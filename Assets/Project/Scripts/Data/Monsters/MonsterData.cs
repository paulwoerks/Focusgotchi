using UnityEngine;

namespace Game.Data
{
    [System.Serializable]
    public class MonsterData
    {
        [SerializeField] private string monsterName;
        [SerializeField] private int count;
        public string Name => monsterName;
        public int Count => count;

        public MonsterData(string monsterName, int count)
        {
            this.monsterName = monsterName;
            this.count = count;
        }
        public void SetCount(int count) => this.count = count;
        public void AddCount(int count) => this.count += count;
    }
}