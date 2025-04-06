using System;
using UnityEngine;

namespace Game.Events
{
    [CreateAssetMenu(fileName = "IntEvent", menuName = "Events/Int Event")]
    public class IntEventSO : BaseEventSO
    {
        [SerializeField] private int value;

        public int Value => value;

        public event Action<int> OnInvoke;

        public void Invoke(int value)
        {
            if (OnInvoke == null) return;
            this.value = value;
            OnInvoke(value);
            RaiseEvent();
        }

        public void Subscribe(Action<int> call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action<int> call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}