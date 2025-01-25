using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Monsters/Database")]
    public class MonstersDB : ScriptableObject
    {
        [SerializeField] MonsterFamilySO[] families;
        private List<MonsterPresetSO> allMonsters = new();
        private List<MonsterPresetSO>[] monstersAtStages = new List<MonsterPresetSO>[3];
        private Dictionary<string, MonsterPresetSO> udidDictionary = new();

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
                foreach (MonsterPresetSO monster in pedigree.Monsters)
                {
                    monstersAtStages[monster.Stage].Add(monster);
                    allMonsters.Add(monster);
                    udidDictionary.Add(monster.UDID, monster);
                }
            }
        }

        public MonsterPresetSO GetRandomMonster() => allMonsters[Random.Range(0, allMonsters.Count)];

        public MonsterPresetSO GerRandomMonsterAtRarity(RaritySO byRarity, int atStage)
        {
            List<MonsterPresetSO> validMonsters = new();

            foreach (MonsterPresetSO monster in monstersAtStages[atStage])
            {
                if (monster.Rarity == byRarity)
                {
                    validMonsters.Add(monster);
                }
            }
            int randomIndex = Random.Range(0, validMonsters.Count);

            return validMonsters[randomIndex];
        }

        public MonsterPresetSO GetMonsterByUDID(string UDID)
        {
            return udidDictionary[UDID];
        }
    }
}
