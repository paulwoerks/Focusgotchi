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
        const string MONSTERS_KEY = "MONSTERS";
        [SerializeField] SessionSO session;
        const string SESSION_HISTORY_KEY = "SESSION_HISTORY";
        [SerializeField] const string TIMESTAMP_KEY = "PAUSE_STAMP";

        [SerializeField] GameSettingsSO settings;
        public const string SETTINGS_KEY = "SETTINGS";
        [Header("Broadcasting on ...")]
        [SerializeField] TimeSpanEventSO OnIdleTimeChanged;


        [Button("Load")]
        public void Load()
        {
            LoadSettings();
            if (debug) Debug.Log("Loading Game ... ");

            SaveSystem localData = ServiceRegistry.FileIO;

            SetMonstersFromData(localData.Load(MONSTERS_KEY, new List<MonsterData>(), debug));
            LoadSessionHistory();

            if (debug) Debug.Log("Game loaded!");
        }

        [Button("Save")]
        public void Save()
        {
            if (debug) Debug.Log("Saving Game ... ");

            SaveSystem localData = ServiceRegistry.FileIO;

            localData.Save(MONSTERS_KEY, ConvertMonstersToMonstersSaveData(monstersDB.GetAllMonsters()), debug);
            localData.Save(SESSION_HISTORY_KEY, session.SessionHistory, debug);

            if (debug) Debug.Log("Game saved!");
        }

        public void LoadSettings()
        {
            if (debug) Debug.Log("loading settings ...");

            Settings storedSettings = new();
            storedSettings.Initialize(true, true, 2, 60, "en", true);
            storedSettings = ServiceRegistry.FileIO.Load(SETTINGS_KEY, storedSettings, debug);
            settings.SetMusic(storedSettings.IsMusicOn);
            settings.SetSound(storedSettings.IsSoundOn);
            settings.SetGraphicsLevel(storedSettings.QualityLevel);
            settings.SetFramerate(storedSettings.Framerate);
            settings.SetLanguage(storedSettings.Language);
            settings.SetHaptics(storedSettings.HasHaptics);

            if (debug) Debug.Log("Settings loaded!");
        }

        public void SaveSettings()
        {
            if (debug) Debug.Log("Saving settings ...");
            Settings settingsToStore = new();
            settingsToStore.Initialize(settings.IsMusicOn, settings.IsSoundOn, settings.GraphicsLevel, settings.Framerate, settings.Language, settings.HasHaptics);
            ServiceRegistry.FileIO.Save(SETTINGS_KEY, settingsToStore, debug);
            if (debug) Debug.Log("Settings saved!");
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
            ServiceRegistry.FileIO.Save(TIMESTAMP_KEY, DateTime.UtcNow.Ticks.ToString(), debug);
        }

        public void LoadTimeStamp()
        {
            string ticksStoredAsString = ServiceRegistry.FileIO.Load(TIMESTAMP_KEY, DateTime.UtcNow.Ticks.ToString(), debug);
            if (ticksStoredAsString == "") return;

            long ticksStored = long.Parse(ticksStoredAsString);
            TimeSpan timePassed = new(DateTime.UtcNow.Ticks - ticksStored);
            if (debug) Debug.Log($"{timePassed.TotalMinutes}:{timePassed.Seconds}");
            OnIdleTimeChanged.Invoke(timePassed);
        }

        void LoadSessionHistory()
        {
            List<SessionData> sessionHistory = ServiceRegistry.FileIO.Load(SESSION_HISTORY_KEY, new List<SessionData>(), debug);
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

    [Serializable]
    public class Settings
    {
        public bool IsMusicOn;
        public bool IsSoundOn;
        public int Framerate;
        public int QualityLevel;
        public string Language;
        public bool HasHaptics;

        // Optional: Eine Methode, um die Werte nach der Deserialisierung zu setzen.
        public void Initialize(bool isMusicOn, bool isSoundOn, int qualityLevel, int framerate, string language, bool hasHaptics)
        {
            IsMusicOn = isMusicOn;
            IsSoundOn = isSoundOn;
            Framerate = framerate;
            QualityLevel = qualityLevel;
            Language = language;
            HasHaptics = hasHaptics;
        }
    }
}