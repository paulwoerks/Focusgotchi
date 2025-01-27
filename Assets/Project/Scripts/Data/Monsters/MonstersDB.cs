using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Monsters/Database")]
    public class MonstersDB : ScriptableObject
    {
        [SerializeField] MonsterFamilySO[] families;
        [SerializeField] protected List<Monster> allMonsters = new();
        private List<Monster>[] monstersAtStages = new List<Monster>[3];
        private Dictionary<string, Monster> udidDictionary = new();
        [HideInInspector] public UnityEvent OnReset;

        private List<Monster> evolvableMonsters = new();

        bool hasEvolvableMonsters => evolvableMonsters.Count > 0;

        public List<Monster> EvolvableMonsters => evolvableMonsters;

        public Action<bool> OnEvolvableMonsterChanged;

        void OnValidate()
        {
            for (int i = 0; i < 3; i++)
            {
                monstersAtStages[i] = new();
            }
            allMonsters = new();
            udidDictionary = new();

            foreach (MonsterFamilySO pedigree in families)
            {
                foreach (MonsterPresetSO preset in pedigree.Monsters)
                {
                    Monster monster = new Monster(preset, 0);
                    monstersAtStages[preset.Stage].Add(monster);
                    allMonsters.Add(monster);
                    udidDictionary.Add(preset.UDID, monster);
                }
            }
        }

        #region Getters
        public Monster GetMonster(string UDID) => udidDictionary[UDID];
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

        public List<Monster> GetAllHighestFamilyMembersUnlocked()
        {
            List<Monster> highestMembers = new();
            foreach (MonsterFamilySO family in families)
            {
                Monster highestMemberUnlocked = null;
                foreach (MonsterPresetSO preset in family.Monsters)
                {
                    Monster monster = udidDictionary[preset.UDID];
                    if (!monster.IsUnlocked) break;
                    highestMemberUnlocked = monster;
                }

                if (highestMemberUnlocked != null)
                {
                    highestMembers.Add(highestMemberUnlocked);
                }
            }
            return highestMembers;
        }
        #endregion

        [Button("Reset All Monsters Count")]
        public void ResetAllMonstersCount()
        {
            List<Monster> monsters = new List<Monster>(udidDictionary.Values);
            foreach (Monster monster in monsters)
            {
                monster.SetCount(0);
            }
            OnReset.Invoke();
        }
        public void SetMonsterCount(string udid, int count)
        {
            Monster monster = udidDictionary[udid];
            monster.SetCount(count);
            UpdateEvolvableMonsters(monster);
        }
        public void AddMonsterCount(string udid, int count)
        {
            Monster monster = udidDictionary[udid];
            udidDictionary[udid].AddCount(count);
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
                OnEvolvableMonsterChanged?.Invoke(hasEvolvableMonsters);
            }
        }
    }
}

