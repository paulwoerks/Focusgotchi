using System;
using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Data/Focus")]
    public class FocusSO : ScriptableObject
    {
        [SerializeField] bool debug;
        [Header("Stats")]
        [SerializeField] EggPreset egg = new();
        public int Slots { get; private set; }
        public int StartTime { get; private set; }
        public int TimeLeft { get; private set; }
        public float TimerProgress { get; private set; }
        public bool IsUpgradable => Enum.IsDefined(typeof(Rarity), (int)egg.rarity + 1);

        [Header("References")]
        [SerializeField] EggDatabaseSO eggDatabase;

        [Header("Listening to ...")]
        [SerializeField] IntEventSO OnSetStartTime;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnRaritySet;
        [SerializeField] IntEventSO OnSlotsSet;
        [SerializeField] StringEventSO OnTimeUpdated;
        [SerializeField] FloatEventSO OnProgressUpdated;
        [SerializeField] VoidEventSO OnTimerEnd;

        public EggPreset Egg => egg;

        void OnEnable()
        {
            OnSetStartTime.Subscribe(SetStartTime, this);
        }

        void OnDisable()
        {
            OnSetStartTime.Unsubscribe(SetStartTime, this);
        }

        public void SetStartTime(int minutes)
        {
            int seconds = minutes * 60;
            StartTime = seconds;
            TimeLeft = StartTime;

            if (debug) Debug.Log($"Set StartTime: {StartTime}");

            SetRarity();
            SetSlots();
        }

        public void SetRarity()
        {
            Rarity rarity = eggDatabase.GetRarity(StartTime, debug);
            if (rarity.Equals(egg.rarity)) return;
            egg = eggDatabase.GetPreset(rarity, debug);
            OnRaritySet?.Invoke(egg.rarity.ToString());
            if (debug) Debug.Log($"Set Rarity: {rarity}");
        }

        public void OnUpgradeRarity()
        {
            int nextIndex = (int)egg.rarity + 1;
            if (!Enum.IsDefined(typeof(Rarity), nextIndex))
            {
                Debug.LogWarning("Next rarity doesnt exist");
                return;
            }
            Rarity nextRarity = (Rarity)((int)egg.rarity + 1);
            egg.rarity = nextRarity;
            if (debug) Debug.Log($"Upgrade Rarity: {egg.rarity}");
        }

        public void SetSlots()
        {
            int minutes = StartTime / 60;
            int interval = 5;

            int newSlots = 3 + (minutes - Egg.minTime) / interval;

            if (Slots.Equals(newSlots)) return;

            Slots = newSlots;
            OnSlotsSet?.Invoke(Slots);
            if (debug) Debug.Log($"Set Slots: {Slots}");
        }

        public void ReduceTime(int seconds = 1)
        {
            if (TimeLeft <= 0) return;
            TimeLeft -= seconds;

            if (TimeLeft <= 0)
            {
                TimeLeft = 0;
                OnTimerEnd?.Invoke();
            }
            OnTimeUpdated?.Invoke(GetTimeToString(TimeLeft));
            OnProgressUpdated?.Invoke(TimerProgress);
        }

        string GetTimeToString(int timeInSeconds)
        {
            string timeString = "";
            int minutes = (int)Mathf.Floor(timeInSeconds / 60);
            int hours = minutes / 60;
            minutes -= 60 * hours;
            int seconds = timeInSeconds % 60;

            if (hours > 0) timeString += $"{hours}:";
            if (minutes < 10) timeString += "0";

            timeString += $"{minutes}:";

            if (seconds < 10) timeString += "0";
            timeString += seconds;
            return timeString;
        }
    }
}
