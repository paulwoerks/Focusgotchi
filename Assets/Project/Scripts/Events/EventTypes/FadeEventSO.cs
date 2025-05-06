using System;
using UnityEngine;

namespace Game.Events
{
    /// <summary>Event with a bool value</summary>
    [CreateAssetMenu(fileName = "FadeEvent", menuName = "Events/Fade Event")]
    public class FadeEventSO : BaseEventSO
    {

        public event Action<float, float, Color> OnInvoke; // calls listeners when triggered.

        ///<summary>Trigger the event</summary>
        public void Invoke(float endValue, float duration, Color desiredColor)
        {
            if (OnInvoke == null) return;
            OnInvoke(endValue, duration, desiredColor);
            RaiseEvent();  // Aufruf der Base-Event-Raise-Methode
        }

        public void Subscribe(Action<float, float, Color> call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action<float, float, Color> call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}