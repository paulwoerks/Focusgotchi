using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Levels.Breeding
{
    public class FocusTimeHandler : MonoBehaviour
    {
        [SerializeField] bool debug;

        [SerializeField] FocusSO currentFocus;

        [Header("Listening to ...")]
        [SerializeField] BoolEventSO OnTimerPause;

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
            currentFocus.SetStartTime(currentFocus.StartTime / 60);
            if (currentFocus.TimeLeft > 0) currentFocus.ReduceTime();
            timer ??= StartCoroutine(UpdateTimer());
        }
#if UNITY_EDITOR
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space)) DebugReduce();
        }

        [Title("Debug Actions")]
        [Button("Reduce 5 Minutes")]
        void DebugReduce()
        {
            currentFocus.ReduceTime(60 * 5);
        }
#endif
        #endregion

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
            while (currentFocus.TimeLeft > 0)
            {
                yield return new WaitForSecondsRealtime(1);
                currentFocus.ReduceTime();
            }
            timer = null;
        }
    }
}