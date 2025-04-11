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
        [SerializeField] MonstersDB monstersDB;
        const string MONSTER_DATA_KEY = "MONSTER_DATA";
        [SerializeField] SessionSO session;
        const string SESSION_HISTORY_DATA_KEY = "SESSION_HISTORY_DATA";
        [SerializeField] const string KEY = "PAUSE_STAMP";

        [SerializeField] GameSettingsSO settings;
        private const string SETTING_LANGUAGE_KEY = "Language";
        private const string SETTING_MUSIC_KEY = "Music";
        private const string SETTING_SOUND_KEY = "Sound";
        private const string SETTING_GRAPHICS_KEY = "Graphics";
        private const string SETTING_FRAMERATE_KEY = "Framerate";
        private const string SETTING_HAPTICS_KEY = "Haptics";
        [Header("Broadcasting on ...")]
        [SerializeField] TimeSpanEventSO OnIdleTimeChanged;


        [Button("Load")]
        public void Load()
        {
            if (debug) Debug.Log("Loading Game ... ");

            SaveSystem localData = ServiceRegistry.FileIO;

            SetMonstersFromData(localData.Load(MONSTER_DATA_KEY, new List<MonsterData>()));
            LoadSessionHistory();

            settings.Language.Set(localData.Load(SETTING_LANGUAGE_KEY, "", debug));
            settings.Music.Set(localData.Load(SETTING_MUSIC_KEY, true, debug));
            settings.Sound.Set(localData.Load(SETTING_SOUND_KEY, true, debug));
            settings.GraphicsQuality.Set(localData.Load(SETTING_GRAPHICS_KEY, 2, debug));
            settings.FrameRate.Set(localData.Load(SETTING_FRAMERATE_KEY, 60, debug));
            settings.Haptics.Set(localData.Load(SETTING_HAPTICS_KEY, true, debug));
        }

        [Button("Save")]
        public void Save()
        {
            if (debug) Debug.Log("Saving Game ... ");

            SaveSystem localData = ServiceRegistry.FileIO;

            localData.Save(MONSTER_DATA_KEY, ConvertMonstersToMonstersSaveData(monstersDB.GetAllMonsters()), debug);
            localData.Save(SESSION_HISTORY_DATA_KEY, session.SessionHistory, debug);

            localData.Save(SETTING_LANGUAGE_KEY, settings.Language.Get());
            localData.Save(SETTING_MUSIC_KEY, settings.Music.Get());
            localData.Save(SETTING_SOUND_KEY, settings.Sound.Get());
            localData.Save(SETTING_GRAPHICS_KEY, settings.GraphicsQuality.Get());
            localData.Save(SETTING_FRAMERATE_KEY, settings.FrameRate.Get());
            localData.Load(SETTING_HAPTICS_KEY, settings.Haptics.Get());
        }

        [Button("Clear")]
        public void Clear()
        {
            monstersDB.ResetAllMonsters();
            session.SetSessionHistory(new List<SessionData>());
            Save();
        }

        public void SaveTimeStamp()
        {
            if (debug) Debug.Log($"Time stored {DateTime.UtcNow}");
            ServiceRegistry.FileIO.Save(KEY, DateTime.UtcNow.Ticks.ToString(), debug);
        }

        public void LoadTimeStamp()
        {
            string ticksStoredAsString = ServiceRegistry.FileIO.Load(KEY, DateTime.UtcNow.Ticks.ToString(), debug);
            if (ticksStoredAsString == "") return;

            long ticksStored = long.Parse(ticksStoredAsString);
            TimeSpan timePassed = new(DateTime.UtcNow.Ticks - ticksStored);
            if (debug) Debug.Log($"{timePassed.TotalMinutes}:{timePassed.Seconds}");
            OnIdleTimeChanged.Invoke(timePassed);
        }

        void LoadSessionHistory()
        {
            List<SessionData> sessionHistory = ServiceRegistry.FileIO.Load(SESSION_HISTORY_DATA_KEY, new List<SessionData>(), debug);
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