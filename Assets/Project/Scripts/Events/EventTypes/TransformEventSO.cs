using System;
using UnityEngine;

namespace Game.Events
{
    [CreateAssetMenu(fileName = "TransformEvent", menuName = "Events/Transform Event")]
    public class TransformEventSO : BaseEventSO
    {
        [SerializeField] private Transform value;

        public Transform Value => value;

        public event Action<Transform> OnInvoke;

        public void Invoke(Transform value)
        {
            if (OnInvoke == null) return;
            this.value = value;
            OnInvoke(value);
            RaiseEvent();
        }

        public void Subscribe(Action<Transform> call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action<Transform> call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}