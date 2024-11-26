using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Data/Monsters/Evolution Tree")]
    public class EvolutionTreeSO : ScriptableObject
    {
        [SerializeField] Rarity rarity;
        [SerializeField] MonsterSO[] monsters;

        public MonsterSO[] Monsters => monsters;

        public MonsterSO GetMonster(int index = 0) => monsters[index];

        public Rarity Rarity => rarity;

        [Button("Apply Tree")]
        public void ApplyTree()
        {
            for (int i = 0; i < monsters.Length; i++)
            {
                monsters[i].SetTree(this);
                int rarityIndex = Mathf.Clamp((int)rarity + i, 0, 6);
                monsters[i].SetRarity((Rarity)rarityIndex);
            }
        }
    }
}
