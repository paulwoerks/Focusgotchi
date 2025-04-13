using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using Game.Events;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Monsters/Database")]
    public class MonstersDB : ScriptableObject, IInitializable
    {
        [SerializeField] bool debug;
        [SerializeField] MonsterFamilySO[] families;
        [SerializeField] protected List<Monster> allMonsters = new();
        private List<Monster>[] monstersAtStages = new List<Monster>[3];
        private Dictionary<string, Monster> nameDictionary = new();
        [HideInInspector] public UnityEvent OnReset;
        [SerializeField] VoidEventSO OnMonstersUpdated;
        private List<Monster> evolvableMonsters = new();

        bool hasEvolvableMonsters => evolvableMonsters.Count > 0;
        public MonsterFamilySO[] Families => families;
        public List<Monster> EvolvableMonsters => evolvableMonsters;

        [SerializeField] IntEventSO OnEvolvableMonsterChanged;

        void OnValidate()
        {
            Initialize();
        }

        public void Initialize()
        {
            for (int i = 0; i < 3; i++)
            {
                monstersAtStages[i] = new();
            }
            allMonsters = new();
            nameDictionary = new();

            foreach (MonsterFamilySO pedigree in families)
            {
                pedigree.Initialize();
                foreach (MonsterPresetSO preset in pedigree.Monsters)
                {
                    Monster monster = new Monster(preset, 0, false);
                    monstersAtStages[preset.Stage].Add(monster);
                    allMonsters.Add(monster);
                    nameDictionary.Add(preset.Name, monster);
                }
            }
        }



        #region Getters
        public Monster GetMonster(string Name) => nameDictionary[Name];
        public List<Monster> GetAllMonsters() => allMonsters;
        public List<Monster> GetMonstersUnlocked()
        {
            List<Monster> monstersUnlocked = new();
            foreach (Monster monster in allMonsters)
            {
                if (monster.IsUnlocked)
                {
                    monstersUnlocked.Add(monster);
                }
            }
            return monstersUnlocked;
        }
        public List<Monster> GetMonstersOfType(RaritySO rarity, int stage, bool unlockedMonstersOnly)
        {
            List<Monster> monstersOfRarity = new();

            foreach (Monster monster in monstersAtStages[stage])
            {
                if (monster.Rarity == rarity)
                {
                    if (unlockedMonstersOnly && monster.Count <= 0)
                    {
                        continue;
                    }
                    monstersOfRarity.Add(monster);
                }
            }
            return monstersOfRarity;
        }
        public Monster GetHighestMonsterUnlocked(MonsterFamilySO family)
        {
            Monster highestMonster = null;
            foreach (MonsterPresetSO preset in family.Monsters)
            {
                Monster monster = nameDictionary[preset.Name];
                if (monster.IsUnlocked) highestMonster = monster;
            }

            return highestMonster;
        }
        #endregion

        [Button("Reset All Monsters")]
        public void ResetAllMonsters()
        {
            if (debug) Debug.Log("ResetAllMonsters() invoked.");
            List<Monster> monsters = new List<Monster>(nameDictionary.Values);
            foreach (Monster monster in monsters)
            {
                monster.SetCount(0);
                monster.SetUnlocked(false);
            }
            OnReset?.Invoke();
            OnMonstersUpdated?.Invoke();
        }
        public void SetMonsterCount(string monsterName, int count)
        {
            if (debug) Debug.Log($"SetMonsterCount({monsterName}, {count}) invoked.");
            Monster monster = nameDictionary[monsterName];
            monster.SetCount(count);
            if (monster.Count > 0 && !monster.IsUnlocked)
            {
                monster.SetUnlocked(true);
            }
            OnMonstersUpdated?.Invoke();
            UpdateEvolvableMonsters(monster);
        }
        public void AddMonsterCount(string monsterName, int count)
        {
            if (debug) Debug.Log($"AddMonsterCount({monsterName}, {count}) invoked.");
            Monster monster = nameDictionary[monsterName];
            monster.AddCount(count);
            if (monster.Count > 0 && !monster.IsUnlocked)
            {
                monster.SetUnlocked(true);
            }
            OnMonstersUpdated?.Invoke();
            UpdateEvolvableMonsters(monster);
        }

        void UpdateEvolvableMonsters(Monster monster)
        {
            bool hadEvolvableMonsters = hasEvolvableMonsters;

            if (monster.CanEvolve && !evolvableMonsters.Contains(monster))
            {
                evolvableMonsters.Add(monster);
            }
            else if (!monster.CanEvolve && evolvableMonsters.Contains(monster))
            {
                evolvableMonsters.Remove(monster);
            }
            if (hadEvolvableMonsters != hasEvolvableMonsters)
            {
                OnEvolvableMonsterChanged?.Invoke(evolvableMonsters.Count);
            }
        }
    }
}

