using System;
using UnityEngine;

namespace Game.Events
{
    [CreateAssetMenu(fileName = "TimeSpanEvent", menuName = "Events/TimeSpan Event")]
    public class TimeSpanEventSO : BaseEventSO
    {
        [SerializeField] private TimeSpan value;

        public TimeSpan Value => value;

        public event Action<TimeSpan> OnInvoke;

        public void Invoke(TimeSpan value)
        {
            if (OnInvoke == null) return;
            this.value = value;
            OnInvoke(value);
            RaiseEvent();
        }

        public void Subscribe(Action<TimeSpan> call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action<TimeSpan> call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}