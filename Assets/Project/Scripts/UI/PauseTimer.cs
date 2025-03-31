using System.Collections;
using UnityEngine;
using TMPro;
using Game.Events;
using System;

namespace Game.UI
{
    public class PauseTimer : MonoBehaviour
    {
        TextMeshProUGUI textMesh;
        int secondsPaused = 0;
        Coroutine timer;

        [Header("Listening to ...")]
        [SerializeField] TimeSpanEventSO OnIdleTimeChanged;

        void Awake()
        {
            textMesh = GetComponent<TextMeshProUGUI>();
        }

        void OnEnable()
        {
            timer = StartCoroutine(UpdateTimer());
            OnIdleTimeChanged?.Subscribe(AddIdleTime, this);
        }

        void OnDisable()
        {
            OnIdleTimeChanged?.Unsubscribe(AddIdleTime, this);
            StopCoroutine(timer);
        }

        void AddIdleTime(TimeSpan idleTime)
        {
            secondsPaused += (int)idleTime.TotalSeconds;
        }

        IEnumerator UpdateTimer()
        {
            while (true)
            {
                textMesh.SetText(GetTimeString(secondsPaused));
                yield return new WaitForSecondsRealtime(1);
                secondsPaused += 1;
            }
        }

        string GetTimeString(int timeInSeconds)
        {
            string timeString = "";

            int minutes = (int)Mathf.Floor(timeInSeconds / 60);
            int seconds = timeInSeconds % 60;

            if (minutes >= 60)
            {
                int hours = (int)Mathf.Floor(minutes / 60);
                timeString += $"{hours}:";
                minutes -= 60 * hours;
            }
            if (minutes < 10) timeString += "0";
            timeString += $"{minutes}:";
            if (seconds < 10) timeString += "0";
            timeString += seconds;
            return timeString;
        }
    }

}