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

        [SerializeField] GameSettingsSO settings;
        public const string SETTINGS_KEY = "SETTINGS";
        [SerializeField] const string TIMESTAMP_KEY = "PAUSE_STAMP";
        [Header("Broadcasting on ...")]
        [SerializeField] TimeSpanEventSO OnIdleTimeChanged;
        [SerializeField] VoidEventSO OnMonstersUpdated;


        [Button("Load")]
        public void Load()
        {
            if (debug) Debug.Log("Loading Game ... ");
            LoadSettings();
            LoadMonsters();
            LoadSessionHistory();

            if (debug) Debug.Log("Game loaded!");
        }

        [Button("Save")]
        public void Save()
        {
            if (debug) Debug.Log("Saving Game ... ");
            SaveMonsters();
            SaveSessionHistory();
            if (debug) Debug.Log("Game saved!");
        }

        public void LoadSettings()
        {
            if (debug) Debug.Log("loading settings ...");

            SettingsData storedSettings = ServiceRegistry.FileIO.Load(SETTINGS_KEY, new SettingsData(true, true, 2, 60, "en", true, false), debug);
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
            SettingsData settingsToStore = new(settings.IsMusicOn, settings.IsSoundOn, settings.GraphicsLevel, settings.Framerate, settings.LanguageCode, settings.HasHaptics, settings.ShowConsole);
            ServiceRegistry.FileIO.Save(SETTINGS_KEY, settingsToStore, debug);
            if (debug) Debug.Log("Settings saved!");
        }

        [Button("Clear")]
        public void Clear()
        {
            monstersDB.ResetAllMonsters();
            session.SetSessionHistory(new List<SessionData>());
            SaveMonsters();
            SaveSessionHistory();
            ServiceRegistry.FileIO.Save(SETTINGS_KEY, new SettingsData(true, true, 2, 60, "en", true, false), debug);
            if (debug) Debug.Log("Clear saved data");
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

        public void SaveSessionHistory()
        {
            ServiceRegistry.FileIO.Save(SESSION_HISTORY_KEY, session.SessionHistory, debug);
        }

        void LoadMonsters()
        {
            List<MonsterData> savedMonsterData = ServiceRegistry.FileIO.Load(MONSTERS_KEY, new List<MonsterData>(), debug);
            foreach (MonsterData data in savedMonsterData)
            {
                Monster monster = monstersDB.GetMonster(data.Name);
                monster.SetUnlocked(data.IsUnlocked);
                monstersDB.SetMonsterCount(monster.Name, data.Count);
            }
            OnMonstersUpdated?.Invoke();

        }

        public void SaveMonsters()
        {
            List<MonsterData> currentMonsterData = new();
            foreach (Monster monster in monstersDB.GetAllMonsters())
            {
                MonsterData data = new(monster.Name, monster.Count, monster.IsUnlocked);
                currentMonsterData.Add(data);
            }
            ServiceRegistry.FileIO.Save(MONSTERS_KEY, currentMonsterData, debug);
        }
    }
}