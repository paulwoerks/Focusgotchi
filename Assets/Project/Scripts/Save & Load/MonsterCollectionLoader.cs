using System.Collections.Generic;
using UnityEngine;
using Game.Data;
using Game.Management;
using Sirenix.OdinInspector;

namespace Game
{
    public class MonsterCollectionLoader : MonoBehaviour
    {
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
                Singleton.PresetsDB.Monsters.SetMonsterCount(monsterData.UDID, monsterData.Count);
            }
        }

        [Button("Save")]
        void Save()
        {
            List<MonsterData> saveData = new();
            foreach (Monster monster in Singleton.PresetsDB.Monsters.GetAll())
            {
                saveData.Add(monster.Data);
            }
            ES3.Save("monsterData", saveData);
        }

        [Button("Clear")]
        public void Clear()
        {
            Singleton.PresetsDB.Monsters.ResetAllMonstersCount();
            Save();
        }

    }
}
