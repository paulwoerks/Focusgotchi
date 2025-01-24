using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.Events;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Monsters/Collection")]
    public class MonsterCollectionSO : ScriptableObject
    {
        [SerializeField] List<Monster> monsters = new();
        public List<Monster> Monsters => monsters;
        [HideInInspector] public UnityEvent OnReset;

        [Button("Clear")]
        public void Clear()
        {
            monsters.Clear();
            ES3.Save("monsterCollection", monsters);
            OnReset.Invoke();
        }

        public List<Monster> GetAll()
        {
            return monsters;
        }

        public void SetCollection(List<Monster> monsters)
        {
            this.monsters = monsters;
        }

        public void AddMonster(MonsterPresetSO type, int amount = 1)
        {
            foreach (Monster monster in monsters)
            {
                if (monster.Type.Equals(type))
                {
                    monster.Add(amount);
                    return;
                }
            }
            monsters.Add(new Monster(type, amount));
        }
    }
}
