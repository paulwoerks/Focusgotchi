using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.Events;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Monsters/Collection")]
    public class MonsterCollectionSO : ScriptableObject
    {
        Dictionary<string, Monster> monsters = new();
        List<MonsterFamilySO> families = new();
        [HideInInspector] public UnityEvent OnReset;

        [Button("Clear")]
        public void Clear()
        {
            monsters.Clear();
            families.Clear();
            OnReset.Invoke();
        }

        void AddFamily(MonsterFamilySO family)
        {
            if (!families.Contains(family))
            {
                families.Add(family);
            }
        }

        public List<Monster> GetAll() => new List<Monster>(monsters.Values);

        public Monster GetMonster(string udid) => monsters[udid];

        public List<Monster> GetAllHighestFamilyMembers()
        {
            List<Monster> highestMembers = new();
            foreach (MonsterFamilySO family in families)
            {
                Monster highestFamilyMemberCollected = monsters[family.Monsters[0].UDID];

                for (int i = 1; i < family.Monsters.Length; i++)
                {
                    string currUDID = family.Monsters[i].UDID;

                    if (!monsters.ContainsKey(currUDID))
                        continue;

                    highestFamilyMemberCollected = monsters[currUDID];
                }
                highestMembers.Add(highestFamilyMemberCollected);
            }
            return highestMembers;
        }

        public void SetCollection(List<Monster> monsters)
        {
            monsters.Clear();
            foreach (Monster monster in monsters)
            {
                this.monsters.Add(monster.Info.UDID, monster);
            }
        }

        public void AddMonster(MonsterPresetSO type, int amount = 1)
        {
            string udid = type.UDID;
            if (monsters.ContainsKey(udid))
            {
                monsters[udid].Add(amount);
            }
            else
            {
                Monster newMonster = new Monster(type, amount);
                monsters.Add(udid, newMonster);
                AddFamily(newMonster.Info.Family);
            }
        }
    }
}
