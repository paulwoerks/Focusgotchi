using System;
using System.Collections.Generic;
using UnityEngine;
using Game.Events;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Session")]
    public class SessionSO : ScriptableObject
    {
        [SerializeField] bool debug;

        [Header("Stats")]

        [SerializeField] private string sessionName;
        [SerializeField] int duration;
        [SerializeField] DateTime timestamp;
        [SerializeField] private Egg egg = new();
        [SerializeField] List<SessionData> sessionHistory = new();
        public Egg Egg => egg;
        public int Duration => duration;
        public List<SessionData> SessionHistory => sessionHistory;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnRaritySet;
        [SerializeField] IntEventSO OnUpgradeSlotsSet;

        public void SetName(string sessionName) => this.sessionName = sessionName;
        public void SetDuration(int duration) => this.duration = duration;
        public void SetSessionHistory(List<SessionData> sessionHistory) => this.sessionHistory = sessionHistory;
        public void AddSessionToHistory(string udid)
        {
            timestamp = DateTime.Now;
            SessionData data = new(sessionName, duration, timestamp.ToString(), udid, egg.MonsterAmount);
            sessionHistory.Add(data);
        }
        public void SetPreset(EggPresetSO preset)
        {
            if (egg.Preset == preset) return;
            egg.SetPreset(preset);

            if (debug) Debug.Log($"Set Egg: {egg.Name}");

            OnRaritySet?.Invoke(egg.Rarity.Name.ToString());
        }

        public void SetUpgradeSlots(int upgradeSlots)
        {
            if (egg.UpgradeSlots.Equals(upgradeSlots)) return;
            egg.SetUpgradeSlots(upgradeSlots);
            OnUpgradeSlotsSet?.Invoke(upgradeSlots);
            if (debug) Debug.Log($"Set Slots: {upgradeSlots}");
        }
    }
}
