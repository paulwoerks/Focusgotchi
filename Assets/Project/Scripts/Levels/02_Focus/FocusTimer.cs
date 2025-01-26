using System.Collections;
using Game.Management;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Levels.Focus
{
    public class FocusTimer : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] int startTimeInSeconds;
        [SerializeField] int timeLeftInSeconds;
        public float TimerProgress => 1f - (float)timeLeftInSeconds / (float)startTimeInSeconds;


        [Header("Listening to ...")]
        [SerializeField] BoolEventSO OnTimerPause;
        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnTimeUpdated;
        [SerializeField] FloatEventSO OnProgressUpdated;
        [SerializeField] VoidEventSO OnTimerEnd;

        Coroutine timer;

        #region Life Cycle
        void OnEnable()
        {
            OnTimerPause.Subscribe(Pause, gameObject);
        }

        void OnDisable()
        {
            OnTimerPause.Unsubscribe(Pause, gameObject);
            if (timer != null) StopCoroutine(UpdateTimer());
        }

        void Start()
        {
            Pause(false);
            startTimeInSeconds = Singleton.Database.Session.Info.Duration * 60;
            timeLeftInSeconds = startTimeInSeconds;

            if (timeLeftInSeconds > 0) ReduceTime();
            timer ??= StartCoroutine(UpdateTimer());
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space)) DebugReduce();
        }

        [Title("Debug Actions")]
        [Button("Reduce 5 Minutes")]
        public void DebugReduce()
        {
            ReduceTime(60 * 5);
        }
        #endregion

        void ReduceTime(int seconds = 1)
        {
            if (timeLeftInSeconds == 0) return;
            timeLeftInSeconds -= seconds;

            timeLeftInSeconds = Mathf.Clamp(timeLeftInSeconds, 0, startTimeInSeconds);

            if (debug) Debug.Log("TimeLeft: " + timeLeftInSeconds);

            OnTimeUpdated?.Invoke(GetTimeToString(timeLeftInSeconds));
            OnProgressUpdated?.Invoke(TimerProgress);

            if (timeLeftInSeconds == 0) OnTimerEnd?.Invoke();
        }

        [Button("Pause")]
        void Pause(bool isPause)
        {
            if (debug) Debug.Log($"{isPause}");

            if (isPause)
            {
                if (timer == null) return;
                StopCoroutine(timer);
                timer = null;
            }
            else
            {
                timer ??= StartCoroutine(UpdateTimer());
            }
        }

        IEnumerator UpdateTimer()
        {
            while (timeLeftInSeconds > 0)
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