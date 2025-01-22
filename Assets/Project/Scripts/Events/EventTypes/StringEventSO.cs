using System;
using UnityEngine;

namespace Game
{
    /// <summary>Event with a string value</summary>
    [CreateAssetMenu(fileName = "StringEvent", menuName = "Events/String Event")]
    public class StringEventSO : BaseEventSO
    {
        [SerializeField] string value;

        public string Value => value;

        public event Action<String> OnInvoke; // calls listeners when triggered.

        ///<summary>Trigger the event</summary>
        public void Invoke(string value)
        {
            if (OnInvoke == null) return;
            this.value = value;
            OnInvoke(value);
        }

        public void Subscribe(Action<string> call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action<string> call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}