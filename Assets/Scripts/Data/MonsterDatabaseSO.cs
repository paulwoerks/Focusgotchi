using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.Events;

namespace Game
{
    [CreateAssetMenu(fileName = "MonsterDatabase", menuName = "Data/Monsters/Database")]
    public class MonsterDatabaseSO : ScriptableObject
    {
        [SerializeField] RarityGroup[] monsters;
        [SerializeField] List<EvolutionTreeSO> evolutionTrees; // Monster ist das ScriptableObject für ein Monster

        [SerializeField] List<MonsterGroup> collection = new();
        public List<MonsterGroup> Collection => collection;

        Dictionary<string, MonsterSO> nameDictionary = new();
        Dictionary<Rarity, List<MonsterSO>> rarityDictionary = new();

        // Events
        public UnityEvent OnReset;

        [Header("Controls")]
        [SerializeField] bool debug;

        [Button("Load")]
        void Load()
        {
            collection = ES3.Load("monsterCollection", collection);
            collection ??= new();
        }

        [Button("Save")]
        void Save()
        {
            ES3.Save("monsterCollection", collection);
        }

        [Button("Clear")]
        public void Clear()
        {
            collection = new();
            ES3.Save("monsterCollection", collection);
            OnReset.Invoke();
        }

        void OnEnable()
        {
            UpdateDictionaries();
            Load();
        }

        void OnDisable()
        {
            Save();
        }

        void UpdateDictionaries()
        {
            foreach (EvolutionTreeSO tree in evolutionTrees)
            {
                foreach (MonsterSO monster in tree.Monsters)
                {
                    if (nameDictionary.ContainsKey(monster.Name)) continue;
                    nameDictionary[monster.Name] = monster;

                    if (!rarityDictionary.ContainsKey(monster.Rarity)) rarityDictionary[monster.Rarity] = new();
                    rarityDictionary[monster.Rarity].Add(monster);
                }
            }
        }

        public MonsterSO GetMonster(string name)
        {
            nameDictionary.TryGetValue(name, out MonsterSO monster);
            return monster;
        }

        public MonsterSO PickRandom() => evolutionTrees[Random.Range(0, evolutionTrees.Count)].Monsters[0];
        public MonsterSO PickMonster(Rarity rarity)
        {
            List<MonsterSO> monsters = rarityDictionary[rarity];
            return monsters[Random.Range(0, monsters.Count)];
        }

        public void AddMonster(MonsterSO monster, int amount = 1)
        {
            MonsterGroup group = null;
            foreach (MonsterGroup collected in collection)
            {
                if (collected.Name.Equals(monster.Name))
                {
                    group = collected;
                    group.Add(amount);
                    return;
                }
            }
            if (group == null) collection.Add(new MonsterGroup(monster, amount));
        }
    }

    [System.Serializable]
    public class RarityGroup
    {
        [SerializeField] Rarity rarity;
        [SerializeField] MonsterSO[] monsters;

        public MonsterSO[] Monsters => monsters;

        public MonsterSO GetRandom() => monsters[Random.Range(0, monsters.Length)];
    }
}
