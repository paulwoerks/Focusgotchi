using System.Collections.Generic;
using UnityEngine;
using Game.Data;
using Game.Management;
using Sirenix.OdinInspector;

namespace Game
{
    public class MonsterCollectionLoader : MonoBehaviour
    {
        [SerializeField] MonsterCollectionSO monsterCollection;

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
            List<MonsterData> saveData = ES3.Load("monsterData", new List<MonsterData>());

            List<Monster> collection = new List<Monster>();
            foreach (MonsterData monsterData in saveData)
            {
                MonsterPresetSO preset = Singleton.PresetsDB.Monsters.GetMonsterByUDID(monsterData.UDID);
                Monster monster = new Monster(preset, monsterData.Count);
                collection.Add(monster);
            }
            monsterCollection.SetCollection(collection);
        }

        [Button("Save")]
        void Save()
        {
            List<MonsterData> saveData = new();
            foreach (Monster monster in monsterCollection.GetAll())
            {
                saveData.Add(monster.Data);
            }
            ES3.Save("monsterData", saveData);
        }

        [Button("Clear")]
        public void Clear()
        {
            monsterCollection.Clear();
            Save();
        }

    }
}
