using System.Collections.Generic;
using UnityEngine;
using Game.Data;
using Game.Management;
using Sirenix.OdinInspector;

namespace Game
{
    public class SaveGameHandler : MonoBehaviour
    {
        const string MONSTER_DATA_KEY = "MONSTER_DATA";
        const string SESSION_HISTORY_DATA_KEY = "SESSION_HISTORY_DATA";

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
            LoadMonsterData();
            LoadSessionHistory();
            Debug.Log("Loaded!");
        }

        void LoadMonsterData()
        {
            List<MonsterData> savedMonsterData = ES3.Load(MONSTER_DATA_KEY, new List<MonsterData>());
            foreach (MonsterData monsterData in savedMonsterData)
            {
                Singleton.Database.Monsters.SetMonsterCount(monsterData.Name, monsterData.Count);
            }
        }

        void LoadSessionHistory()
        {
            List<SessionData> sessionHistory = ES3.Load(SESSION_HISTORY_DATA_KEY, new List<SessionData>());
            Singleton.Database.Session.SetSessionHistory(sessionHistory);
            foreach (SessionData info in sessionHistory)
            {
                Singleton.Database.Monsters.GetMonster(info.MonsterName).AddSession(info);
            }
        }

        [Button("Save")]
        void Save()
        {
            SaveMonsterData();
            ES3.Save(SESSION_HISTORY_DATA_KEY, Singleton.Database.Session.SessionHistory);
            Debug.Log("Saved!");
        }

        void SaveMonsterData()
        {
            List<MonsterData> monsterData = new();
            foreach (Monster monster in Singleton.Database.Monsters.GetAllMonsters())
            {
                MonsterData data = new MonsterData(monster.Name, monster.Count);
                monsterData.Add(data);
            }
            ES3.Save(MONSTER_DATA_KEY, monsterData);
        }

        [Button("Clear")]
        public void Clear()
        {
            Singleton.Database.Monsters.ResetAllMonstersCount();
            Singleton.Database.Session.SetSessionHistory(new List<SessionData>());
            Save();
        }

    }
}