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
            Debug.Log("Loading Game ... ");
            SetMonstersFromData(ES3.Load(MONSTER_DATA_KEY, new List<MonsterData>()));
            LoadSessionHistory();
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
            Debug.Log("Saving Game ... ");
            ES3.Save(MONSTER_DATA_KEY, ConvertMonstersToMonstersSaveData(Singleton.Database.Monsters.GetAllMonsters()));
            ES3.Save(SESSION_HISTORY_DATA_KEY, Singleton.Database.Session.SessionHistory);
        }

        [Button("Clear")]
        public void Clear()
        {
            Singleton.Database.Monsters.ResetAllMonsters();
            Singleton.Database.Session.SetSessionHistory(new List<SessionData>());
            Save();
        }

        void SetMonstersFromData(List<MonsterData> monstersSaveData)
        {
            foreach (MonsterData data in monstersSaveData)
            {
                Monster monster = Singleton.Database.Monsters.GetMonster(data.Name);
                monster.SetUnlocked(data.IsUnlocked);
                monster.SetCount(data.Count);
            }
        }

        List<MonsterData> ConvertMonstersToMonstersSaveData(List<Monster> monsters)
        {
            List<MonsterData> monsterDataList = new();
            foreach (Monster monster in monsters)
            {
                monsterDataList.Add(new MonsterData(monster.Name, monster.Count, monster.IsUnlocked));
            }
            return monsterDataList;
        }
    }
}