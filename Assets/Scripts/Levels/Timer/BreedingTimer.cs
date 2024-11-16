using System.Collections;
using UnityEngine;

namespace Game
{
    public class BreedingTimer : MonoBehaviour
    {
        int initialSeconds;
        [SerializeField] int secondsLeft = 0;

        Coroutine timer;

        [Header("Listening to ...")]
        [SerializeField] IntEventSO OnTimerSet;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnTimerUpdated;
        [SerializeField] FloatEventSO OnTimerProgressUpdated;
        [SerializeField] VoidEventSO OnTimerEnd;

        private void Start()
        {
            SetTimer(OnTimerSet.Value);
            if (timer == null) timer = StartCoroutine(UpdateTimer());
        }

        private void OnDisable()
        {
            if (timer != null)
            {
                StopCoroutine(timer);
                timer = null;
            }
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                ReduceTime(60 * 5); // - 5 Minutes
        }
#endif

        void SetTimer(int startTimeInMinutes)
        {
            initialSeconds = startTimeInMinutes * 60;
            secondsLeft = initialSeconds;
        }

        IEnumerator UpdateTimer()
        {
            if (secondsLeft > 0) ReduceTime(1);
            while (secondsLeft > 0)
            {
                yield return new WaitForSecondsRealtime(1);
                ReduceTime(1);
            }
            timer = null;
        }

        void ReduceTime(int secondsToReduce)
        {
            if (secondsLeft <= 0) return;

            secondsLeft -= secondsToReduce;

            if (secondsLeft < 0) secondsLeft = 0;


            float progress = (float)secondsLeft / (float)initialSeconds;
            OnTimerProgressUpdated?.Invoke(progress);

            OnTimerUpdated?.Invoke(GetTimeString(secondsLeft));

            if (secondsLeft == 0) OnTimerEnd?.Invoke();
        }

        string GetTimeString(int timeInSeconds)
        {
            string timeString = "";

            int minutes = (int)Mathf.Floor(timeInSeconds / 60);
            int seconds = timeInSeconds % 60;

            if (minutes >= 60)
            {
                timeString += $"{(int)Mathf.Floor(minutes / 60)}:";
                minutes %= 60;
            }
            if (minutes < 10) timeString += "0";
            timeString += $"{minutes}:";
            if (seconds < 10) timeString += "0";
            timeString += seconds;
            return timeString;
        }
    }
}
