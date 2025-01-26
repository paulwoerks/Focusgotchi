using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Session")]
    public class SessionSO : ScriptableObject
    {
        [SerializeField] bool debug;

        [Header("Stats")]
        [SerializeField] SessionInfo info = new("", 0, DateTime.Now.ToString(), "");
        [SerializeField] List<SessionInfo> sessionHistory = new();
        [SerializeField] private Egg egg = new();
        public SessionInfo Info => info;
        public Egg Egg => egg;
        public List<SessionInfo> SessionHistory => sessionHistory;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnRaritySet;
        [SerializeField] IntEventSO OnUpgradeSlotsSet;

        public void SetName(string sessionName) => info.SetName(sessionName);
        public void SetDuration(int duration) => info.SetDuration(duration);
        public void SetTimeStamp() => info.SetTimeStamp();
        public void SetSessionHistory(List<SessionInfo> sessionHistory) => this.sessionHistory = sessionHistory;
        public void AddSessionToHistory() => sessionHistory.Add(info);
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
