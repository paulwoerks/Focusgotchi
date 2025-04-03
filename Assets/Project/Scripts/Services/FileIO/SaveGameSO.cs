using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Game.Events;
using System;
using Game.Data;

namespace Game.Services.FileIO
{
    [CreateAssetMenu(fileName = "SaveGame", menuName = "FileIO/Save Game")]
    public class SaveGameSO : ScriptableObject
    {
        [SerializeField] bool debug;
        const string MONSTER_DATA_KEY = "MONSTER_DATA";
        const string SESSION_HISTORY_DATA_KEY = "SESSION_HISTORY_DATA";
        [SerializeField] const string KEY = "PAUSE_STAMP";
        [SerializeField] MonstersDB monstersDB;
        [SerializeField] SessionSO session;
        [Header("Broadcasting on ...")]
        [SerializeField] TimeSpanEventSO OnIdleTimeChanged;

        [Button("Load")]
        public void LoadGame()
        {
            if (debug) Debug.Log("Loading Game ... ");
            SetMonstersFromData(ServiceRegistry.FileIO.Load(MONSTER_DATA_KEY, new List<MonsterData>()));
            LoadSessionHistory();
        }

        [Button("Save")]
        public void SaveGame()
        {
            if (debug) Debug.Log("Saving Game ... ");
            ServiceRegistry.FileIO.Save(MONSTER_DATA_KEY, ConvertMonstersToMonstersSaveData(monstersDB.GetAllMonsters()));
            ServiceRegistry.FileIO.Save(SESSION_HISTORY_DATA_KEY, session.SessionHistory);
        }

        [Button("Clear")]
        public void Clear()
        {
            monstersDB.ResetAllMonsters();
            session.SetSessionHistory(new List<SessionData>());
            SaveGame();
        }

        public void SaveTimeStamp()
        {
            if (debug) Debug.Log($"Time stored {DateTime.UtcNow}");
            PlayerPrefs.SetString(KEY, DateTime.UtcNow.Ticks.ToString());
        }

        public void LoadTimeStamp()
        {
            string ticksStoredAsString = PlayerPrefs.GetString(KEY);
            if (ticksStoredAsString == null) return;

            long ticksStored = long.Parse(ticksStoredAsString);
            TimeSpan timePassed = new(DateTime.UtcNow.Ticks - ticksStored);
            if (debug) Debug.Log($"{timePassed.TotalMinutes}:{timePassed.Seconds}");
            OnIdleTimeChanged.Invoke(timePassed);
        }

        void LoadSessionHistory()
        {
            List<SessionData> sessionHistory = ServiceRegistry.FileIO.Load(SESSION_HISTORY_DATA_KEY, new List<SessionData>());
            session.SetSessionHistory(sessionHistory);
            foreach (SessionData info in sessionHistory)
            {
                monstersDB.GetMonster(info.MonsterName).AddSession(info);
            }
        }

        void SetMonstersFromData(List<MonsterData> monstersSaveData)
        {
            foreach (MonsterData data in monstersSaveData)
            {
                Monster monster = monstersDB.GetMonster(data.Name);
                monster.SetUnlocked(data.IsUnlocked);
                monstersDB.SetMonsterCount(monster.Name, data.Count);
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