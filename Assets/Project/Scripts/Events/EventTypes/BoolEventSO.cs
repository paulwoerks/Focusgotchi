using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Events
{
    /// <summary>Event with a bool value</summary>
    [CreateAssetMenu(fileName = "BoolEvent", menuName = "Events/Bool Event")]
    public class BoolEventSO : BaseEventSO
    {
        [SerializeField] bool value;

        public bool Value => value;

        public event Action<bool> OnInvoke; // calls listeners when triggered.

        [Button("Invoke Current Value")]
        private void InvokeCurrentValue()
        {
            Invoke(value);
        }

        ///<summary>Trigger the event</summary>
        public void Invoke(bool value)
        {
            if (OnInvoke == null) return;
            this.value = value;
            OnInvoke(value);
            RaiseEvent();  // Aufruf der Base-Event-Raise-Methode
        }

        public void Subscribe(Action<bool> call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action<bool> call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}