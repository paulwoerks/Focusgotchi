using System;
using UnityEngine;

namespace Game.Events
{
    [CreateAssetMenu(fileName = "StringEvent", menuName = "Events/String Event")]
    public class StringEventSO : BaseEventSO
    {
        [SerializeField] private string value;

        public string Value => value;

        public event Action<string> OnInvoke;

        public void InvokeCurrentValue()
        {
            Invoke(value);
        }

        public void Invoke(string value)
        {
            if (OnInvoke == null) return;
            this.value = value;
            OnInvoke(value);
            RaiseEvent();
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