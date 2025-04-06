using System;
using UnityEngine;

namespace Game.Events
{
    [CreateAssetMenu(fileName = "FloatEvent", menuName = "Events/Float Event")]
    public class FloatEventSO : BaseEventSO
    {
        [SerializeField] private float value;

        public float Value => value;

        public event Action<float> OnInvoke; // calls listeners when triggered.

        public void Invoke(float value)
        {
            if (OnInvoke == null) return;
            this.value = value;
            OnInvoke(value);
            RaiseEvent();  // Ensure RaiseEvent is called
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
