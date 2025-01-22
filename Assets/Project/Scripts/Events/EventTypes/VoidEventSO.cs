using System;
using UnityEngine;

namespace Game
{
    /// <summary>Event with no value</summary>
    [CreateAssetMenu(fileName = "VoidEvent", menuName = "Events/Void Event")]
    public class VoidEventSO : BaseEventSO
    {
        public event Action OnInvoke; // calls listeners when triggered.

        ///<summary>Trigger the event</summary>
        public void Invoke()
        {
            if (debug) Debug.Log($"{name}.Invoke()");
            if (OnInvoke != null) OnInvoke();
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
