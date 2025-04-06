using System;
using UnityEngine;

namespace Game.Events
{
    [CreateAssetMenu(fileName = "VoidEvent", menuName = "Events/Void Event")]
    public class VoidEventSO : BaseEventSO
    {
        public event Action OnInvoke;

        public void Invoke()
        {
            if (OnInvoke == null) return;
            OnInvoke();
            RaiseEvent();
        }

        public void Subscribe(Action call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}