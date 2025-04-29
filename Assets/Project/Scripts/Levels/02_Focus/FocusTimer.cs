using System;
using System.Collections;
using Game.Data;
using Game.Events;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Levels.Focus
{
    public class FocusTimer : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] long initialTicks;
        [SerializeField] long ticksLeft;

        const int TICKS_PER_SECOND = 10000000;
        public int SecondsLeft => (int)(ticksLeft / TICKS_PER_SECOND);
        public int TotalSeconds => (int)(initialTicks / TICKS_PER_SECOND);
        public float TimerProgress => 1f - (float)SecondsLeft / (float)TotalSeconds;

        public bool HasTimeLeft => ticksLeft > 0;

        [SerializeField] SessionSO session;

        [Header("Listening to ...")]
        [SerializeField] BoolEventSO OnTimerPause;
        [SerializeField] TimeSpanEventSO OnIdleTimeChanged;
        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnTimeUpdated;
        [SerializeField] FloatEventSO OnProgressUpdated;
        [SerializeField] UnityEvent OnTimerEnd;
        Coroutine timer;

        #region Life Cycle
        void OnEnable()
        {
            OnTimerPause.Subscribe(SetTimerPaused, gameObject);
            //OnIdleTimeChanged.Subscribe(AddIdleTime, this);
        }

        void OnDisable()
        {
            OnTimerPause.Unsubscribe(SetTimerPaused, gameObject);
            //OnIdleTimeChanged.Unsubscribe(AddIdleTime, this);
            SetTimerPaused(true);
        }

        void OnApplicationFocus(bool hasFocus) => SetTimerPaused(!hasFocus);

        void Start()
        {
            int sessionDurationInSeconds = session.Duration * 60;
#if UNITY_EDITOR
            if (sessionDurationInSeconds <= 0)
            {
                sessionDurationInSeconds = 5 * 60; // For Debugging purposes when testing the scene without setting a timer
            }
#endif
            initialTicks = (long)sessionDurationInSeconds * TICKS_PER_SECOND;
            ticksLeft = initialTicks;

            ReduceTime();
            SetTimerPaused(false);
        }

        void AddIdleTime(TimeSpan idleTime)
        {
            bool isTimerPaused = OnTimerPause.Value;
            if (isTimerPaused) return;
            ReduceTime((int)idleTime.Ticks);
        }

        [Title("Debug Actions")]
        [Button("Reduce 5 Minutes")]
        public void DebugReduce()
        {
            long ticksToReduce = (long)60 * 5 * TICKS_PER_SECOND;
            ReduceTime(ticksToReduce);
        }
        #endregion

        void ReduceTime(long ticks = TICKS_PER_SECOND)
        {
            if (!HasTimeLeft) return;
            ticksLeft -= ticks;

            if (ticksLeft < 0) ticksLeft = 0;

            if (debug) Debug.Log("TimeLeft: " + SecondsLeft);

            OnTimeUpdated?.Invoke(GetTimeToString(SecondsLeft));
            OnProgressUpdated?.Invoke(TimerProgress);

            if (!HasTimeLeft) OnTimerEnd?.Invoke();
        }
        void SetTimerPaused(bool isPaused)
        {
            if (debug) Debug.Log($"Timer paused = {isPaused}");
            if (!isPaused)
            {
                timer ??= StartCoroutine(UpdateTimer());
            }
            else
            {
                if (timer == null) return;
                StopCoroutine(timer);
                timer = null;
            }
        }

        IEnumerator UpdateTimer()
        {
            while (ticksLeft > 0)
            {
                yield return new WaitForSecondsRealtime(1);
                ReduceTime();
            }
            timer = null;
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