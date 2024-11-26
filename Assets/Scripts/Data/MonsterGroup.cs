using UnityEngine;

namespace Game
{
    [System.Serializable]
    public class MonsterGroup
    {
        [SerializeField] string monsterName;
        [SerializeField] int quantity;
        public string Name => monsterName;
        public int Quantity => quantity;

        public MonsterGroup(MonsterSO monster, int quantity)
        {
            monsterName = monster.Name;
            this.quantity = quantity;
        }

        public void Add(int amount)
        {
            quantity += amount;
        }
    }
}
