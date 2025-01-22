using System;
using UnityEngine;

namespace Game
{
    /// <summary>Event with a float value</summary>
    [CreateAssetMenu(fileName = "FloatEvent", menuName = "Events/Float Event")]
    public class FloatEventSO : BaseEventSO
    {
        [SerializeField] float value;

        public float Value => value;

        public event Action<float> OnInvoke; // calls listeners when triggered.

        ///<summary>Trigger the event</summary>
        public void Invoke(float value)
        {
            if (OnInvoke == null) return;
            this.value = value;
            OnInvoke(value);
        }

        public void Subscribe(Action<float> call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action<float> call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}
