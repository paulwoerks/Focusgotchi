using System;
using UnityEngine;

namespace Game.Events
{
    /// <summary>Event with a string value</summary>
    [CreateAssetMenu(fileName = "TimeSpanEvent", menuName = "Events/TimeSpan Event")]
    public class TimeSpanEventSO : BaseEventSO
    {
        [SerializeField] TimeSpan value;

        public TimeSpan Value => value;

        public event Action<TimeSpan> OnInvoke; // calls listeners when triggered.

        ///<summary>Trigger the event</summary>
        public void Invoke(TimeSpan value)
        {
            if (OnInvoke == null) return;
            this.value = value;
            OnInvoke(value);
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
