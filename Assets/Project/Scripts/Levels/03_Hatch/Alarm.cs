using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Game.Services;
using Game.Services.Audio;

namespace Game.Levels.Hatch
{
    public class Alarm : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] PoolableAudio SFX_alarm;
        [Header("Broadcasting on ...")]
        [SerializeField] UnityEvent OnTriggerVibration;
        Coroutine alarmRoutine;
        void Start()
        {
            StartAlarm();
        }
        void StartAlarm()
        {
            if (alarmRoutine != null) return;
            if (debug) Debug.Log("Start Alarm");
            alarmRoutine = StartCoroutine(AlarmRoutine());
            ServiceRegistry.Audio.Play(SFX_alarm);
        }

        public void StopAlarm()
        {
            if (alarmRoutine == null) return;
            if (debug) Debug.Log("Stop Alarm");
            StopCoroutine(alarmRoutine);
            ServiceRegistry.Audio.Stop(SFX_alarm);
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
