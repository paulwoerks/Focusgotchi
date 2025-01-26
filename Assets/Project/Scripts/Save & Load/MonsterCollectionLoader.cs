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
            List<MonsterData> savedMonsterData = ES3.Load("monsterData", new List<MonsterData>());
            foreach (MonsterData monsterData in savedMonsterData)
            {
                Singleton.Database.Monsters.SetMonsterCount(monsterData.UDID, monsterData.Count);
            }

            List<SessionInfo> sessionHistory = ES3.Load("sessionHistory", new List<SessionInfo>());
            Singleton.Database.Session.SetSessionHistory(sessionHistory);
            foreach (SessionInfo info in sessionHistory)
            {
                Singleton.Database.Monsters.GetMonster(info.UDID).AddSession(info);
            }
        }

        [Button("Save")]
        void Save()
        {
            List<MonsterData> monsterData = new();
            foreach (Monster monster in Singleton.Database.Monsters.GetAllMonsters())
            {
                monsterData.Add(monster.Data);
            }

            ES3.Save("sessionHistory", Singleton.Database.Session.SessionHistory);
        }

        [Button("Clear")]
        public void Clear()
        {
            Singleton.Database.Monsters.ResetAllMonstersCount();
            Singleton.Database.Session.SetSessionHistory(new List<SessionInfo>());
            Save();
        }

    }
}
