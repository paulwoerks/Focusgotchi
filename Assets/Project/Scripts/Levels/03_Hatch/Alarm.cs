using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Game.Services.Audio;

namespace Game.Levels.Hatch
{
    public class Alarm : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] PoolableAudio SFX_alarm;
        [Header("Broadcasting on ...")]
        [SerializeField] UnityEvent OnTriggerVibration;
        Coroutine vibrationRoutine;
        Coroutine soundRoutine;
        void Start()
        {
            StartAlarm();
        }

        void OnDisable()
        {
            StopAlarm();
        }
        void StartAlarm()
        {
            vibrationRoutine ??= StartCoroutine(Vibrate());
            soundRoutine ??= StartCoroutine(PlaySound());
            if (debug) Debug.Log("Start Alarm");
        }

        public void StopAlarm()
        {
            if (vibrationRoutine != null)
            {
                StopCoroutine(vibrationRoutine);
                vibrationRoutine = null;
            }
            if (soundRoutine != null)
            {
                SFX_alarm.Stop();
                StopCoroutine(soundRoutine);
                soundRoutine = null;
            }
            if (debug) Debug.Log("Stop Alarm");
        }

        IEnumerator Vibrate()
        {
            while (true)
            {
                OnTriggerVibration?.Invoke();
                yield return new WaitForSeconds(1);
            }
        }
        IEnumerator PlaySound()
        {
            while (true)
            {
                SFX_alarm.Play();
                yield return new WaitForSeconds(6);
            }
        }
    }
}
