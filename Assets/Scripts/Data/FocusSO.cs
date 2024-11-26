using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Data/Focus")]
    public class FocusSO : ScriptableObject
    {
        [SerializeField] bool debug;
        [Header("Stats")]
        [SerializeField] EggPreset egg;
        public int Slots { get; private set; }
        public int StartTime { get; private set; }
        public int TimeLeft { get; private set; }
        public float TimerProgress => 1f - (float)TimeLeft / (float)StartTime;
        public bool IsUpgradable => Enum.IsDefined(typeof(Rarity), (int)egg.Rarity + 1);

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
#if UNITY_EDITOR
        [Button("Add StartTime")]
        void AddStartTime()
        {
            SetStartTime(StartTime + 5);
        }
#endif
        public void Reset()
        {
            egg = null;
        }
        public void SetStartTime(int minutes)
        {
            int seconds = minutes * 60;
            StartTime = seconds;
            TimeLeft = StartTime;

            if (debug) Debug.Log($"Set StartTime: {StartTime}");

            SetRarity(eggDatabase.GetRarity(StartTime, debug));
            SetSlots(StartTime);
        }

        public void OnUpgradeRarity()
        {
            int nextIndex = (int)egg.Rarity + 1;
            if (!Enum.IsDefined(typeof(Rarity), nextIndex))
            {
                Debug.LogWarning("Next rarity doesnt exist");
                return;
            }
            Rarity nextRarity = (Rarity)((int)egg.Rarity + 1);
            SetRarity(nextRarity);
        }

        void SetRarity(Rarity to)
        {
            if (egg != null && to.Equals(egg.Rarity)) return;
            egg = eggDatabase.GetPreset(to, debug);
            OnRaritySet?.Invoke(egg.Rarity.ToString());
        }

        public void SetSlots(int startTime)
        {
            int minutes = startTime / 60;
            int interval = 5;

            int newSlots = 3 + (minutes - Egg.MinTime) / interval;

            if (Slots.Equals(newSlots)) return;

            Slots = newSlots;
            OnSlotsSet?.Invoke(Slots);
            if (debug) Debug.Log($"Set Slots: {Slots}");
        }

        public void ReduceTime(int seconds = 1)
        {
            if (TimeLeft == 0) return;
            TimeLeft -= seconds;

            TimeLeft = Mathf.Clamp(TimeLeft, 0, StartTime);

            if (debug) Debug.Log("TimeLeft: " + TimeLeft);

            OnTimeUpdated?.Invoke(GetTimeToString(TimeLeft));
            OnProgressUpdated?.Invoke(TimerProgress);

            if (TimeLeft == 0) OnTimerEnd?.Invoke();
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
