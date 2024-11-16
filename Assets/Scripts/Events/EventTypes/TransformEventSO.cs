using System;
using UnityEngine;

/// <summary>Channel with an Integer value</summary>
[CreateAssetMenu(fileName = "TransformEvent", menuName = "Events/Transform Event")]
public class TransformEventSO : BaseEventSO
{
    event Action<Transform> Event; // calls listeners when triggered.

    ///<summary>Trigger the event</summary>
    public void Invoke(Transform value)
    {
        Event?.Invoke(value);
    }

    public void Subscribe(Action<Transform> action, object subscriber)
    {
        Event += action;
        base.Subscribe(subscriber);
    }

    public void Unsubscribe(Action<Transform> action, object subscriber)
    {
        Event -= action;
        base.Unsubscribe(subscriber);
    }
}