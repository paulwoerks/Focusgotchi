using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

namespace Game
{
    [CreateAssetMenu(fileName = "MonsterDatabase", menuName = "Data/Monsters/Database")]
    public class MonsterDatabaseSO : ScriptableObject
    {
        [SerializeField] List<MonsterInformationSO> informations; // Monster ist das ScriptableObject für ein Monster
        [SerializeField] List<MonsterGroup> collection = new();
        public List<MonsterGroup> Collection => collection;

        Dictionary<string, MonsterInformationSO> nameDictionary = new();
        Dictionary<Rarity, List<MonsterInformationSO>> rarityDictionary = new();

        [Header("Controls")]
        [SerializeField] bool debug;
        [Button("Load")]
        void Load()
        {
            collection = ES3.Load("monsterCollection", collection);
        }

        [Button("Save")]
        void Save()
        {
            ES3.Save("monsterCollection", collection);
        }

        [Button("Clear")]
        void Clear()
        {
            collection = new();
            ES3.Save("monsterCollection", collection);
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
            foreach (MonsterInformationSO monster in informations)
            {
                if (nameDictionary.ContainsKey(monster.name)) continue;

                nameDictionary[monster.name] = monster;
                if (!rarityDictionary.ContainsKey(monster.Rarity)) rarityDictionary[monster.Rarity] = new();
                rarityDictionary[monster.rarity].Add(monster);
            }
        }

        public MonsterInformationSO GetInfo(string name)
        {
            nameDictionary.TryGetValue(name, out MonsterInformationSO monster);
            return monster;
        }

        public MonsterInformationSO PickRandom() => informations[Random.Range(0, informations.Count)];
        public List<MonsterInformationSO> GetRarityGroup(Rarity rarity) => rarityDictionary[rarity];

        public void AddMonster(string name, int amount = 1)
        {
            MonsterGroup group = null;
            foreach (MonsterGroup collected in collection)
            {
                if (collected.name.Equals(name))
                {
                    group = collected;
                    group.quantity += amount;
                    return;
                }
            }
            if (group == null) collection.Add(new MonsterGroup(name, amount));
        }
    }
}
