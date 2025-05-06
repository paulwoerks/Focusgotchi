using System;
using UnityEngine;

namespace Game.Services
{
    /// <summary>Event with a Scene Request</summary>
    [CreateAssetMenu(fileName = "SceneRequest", menuName = "Events/Scene Request")]
    public class SceneRequestSO : BaseEventSO
    {
        public event Action<SceneReference, float, Color> OnInvoke; // calls listeners when triggered.

        ///<summary>Trigger the event</summary>
        public void Invoke(SceneReference scene, float duration, Color desiredColor)
        {
            if (OnInvoke == null) return;
            OnInvoke(scene, duration, desiredColor);
            RaiseEvent();  // Aufruf der Base-Event-Raise-Methode
        }

        public void Subscribe(Action<SceneReference, float, Color> call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action<SceneReference, float, Color> call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}