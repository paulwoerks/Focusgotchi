using System.Collections;
using UnityEngine;

namespace Game.Levels.Breeding
{
    public class BreedingTimer : MonoBehaviour
    {
        [SerializeField] bool debug;

        [Header("Listening to ...")]
        [SerializeField] IntEventSO OnTimerSet;
        [SerializeField] BoolEventSO OnTimerPause;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnStartTimeSet;
        [SerializeField] StringEventSO OnTimerUpdated;
        [SerializeField] FloatEventSO OnTimerProgressUpdated;
        [SerializeField] VoidEventSO OnTimerEnd;

        Coroutine timer;
        int secondsSet;
        int secondsLeft;

        #region Life Cycle
        private void Awake()
        {
            SetTimer(OnTimerSet.Value);
        }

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
            OnStartTimeSet?.Invoke(GetTimeString(secondsSet));
            if (secondsLeft > 0) ReduceTime(1);
        }
#if UNITY_EDITOR
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ReduceTime(60 * 5);
            }
        }
#endif
        #endregion

        public void SetTimer(int minutesSet, int secondsLeft = -1)
        {
            secondsSet = minutesSet * 60;
            this.secondsLeft = secondsLeft < 0 ? this.secondsSet : secondsLeft;
            if (debug) Debug.Log($"Set: {this.secondsLeft} / {this.secondsSet}");

            timer ??= StartCoroutine(UpdateTimer());
        }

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

        void ReduceTime(int secondsToReduce)
        {
            if (secondsLeft <= 0) return;

            secondsLeft -= secondsToReduce;

            if (secondsLeft < 0) secondsLeft = 0;


            float progress = 1 - (float)secondsLeft / (float)secondsSet;
            OnTimerProgressUpdated?.Invoke(progress);

            OnTimerUpdated?.Invoke(GetTimeString(secondsLeft));

            if (secondsLeft == 0) OnTimerEnd?.Invoke();
        }

        string GetTimeString(int timeInSeconds)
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

        IEnumerator UpdateTimer()
        {
            while (secondsLeft > 0)
            {
                yield return new WaitForSecondsRealtime(1);
                ReduceTime(1);
            }
            timer = null;
        }
    }
}