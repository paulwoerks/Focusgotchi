using System.Collections.Generic;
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
        public List<Monster> GetAll() => allMonsters;
        public Monster GetRandomMonster() => allMonsters[Random.Range(0, allMonsters.Count)];

        public Monster GerRandomMonsterAtRarity(RaritySO byRarity, int atStage)
        {
            List<Monster> monstersOfRarity = new();

            foreach (Monster monster in monstersAtStages[atStage])
            {
                if (monster.Rarity == byRarity)
                {
                    monstersOfRarity.Add(monster);
                }
            }
            int randomIndex = Random.Range(0, monstersOfRarity.Count);

            return monstersOfRarity[randomIndex];
        }

        public Monster GetMonsterByUDID(string UDID)
        {
            return udidDictionary[UDID];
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
                    if (!monster.isUnlocked) break;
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

        #region Setters
        #endregion 
        public void ResetAllMonstersCount()
        {
            List<Monster> monsters = new List<Monster>(udidDictionary.Values);
            foreach (Monster monster in monsters)
            {
                monster.SetCount(0);
            }
            OnReset.Invoke();
        }
        public void SetMonsterCount(string udid, int count) => udidDictionary[udid].SetCount(count);
        public void AddMonsterCount(string udid, int count) => udidDictionary[udid].AddCount(count);
    }
}

