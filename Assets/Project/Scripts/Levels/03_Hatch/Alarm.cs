using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Levels.Hatch
{
    public class Alarm : MonoBehaviour
    {
        [SerializeField] UnityEvent OnTriggerVibration;
        Coroutine alarmRoutine;
        void Start()
        {
            StartAlarm();
        }
        void StartAlarm()
        {
            if (alarmRoutine != null) return;

            alarmRoutine = StartCoroutine(AlarmRoutine());
            // Loop Vibration
            // Loop Sound
        }

        public void StopAlarm()
        {
            if (alarmRoutine == null) return;

            StopCoroutine(alarmRoutine);

            // Stop Vibration
            // Stop Sound
        }

        IEnumerator AlarmRoutine()
        {
            while (true)
            {
                OnTriggerVibration?.Invoke();
                yield return new WaitForSeconds(1);
            }
        }
    }
}
