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

        public UnityEvent OnReset;

        void OnEnable()
        {
            Load();
        }

        void OnDisable()
        {
            Save();
        }

        [Button("Load")]
        void Load()
        {
            monsters = ES3.Load("monsterCollection", monsters);
            monsters ??= new();
        }

        [Button("Save")]
        void Save()
        {
            ES3.Save("monsterCollection", monsters);
        }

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

        public void Add(MonsterPresetSO type, int amount = 1)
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

        [System.Serializable]
        public class Monster
        {
            [SerializeField] MonsterPresetSO type;
            [SerializeField] int amount;

            public MonsterPresetSO Type => type;
            public int Amount => amount;

            public Monster(MonsterPresetSO type, int amount = 1)
            {
                this.type = type;
                this.amount = amount;
            }

            public void Add(int amount)
            {
                this.amount += amount;
            }
        }
    }
}
