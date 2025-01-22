using System;
using UnityEngine;

/// <summary>Channel with an Integer value</summary>
[CreateAssetMenu(fileName = "IntEvent", menuName = "Events/Int Event")]
public class IntEventSO : BaseEventSO
{
    [SerializeField] int value;
    public int Value => value;
    public event Action<int> OnInvoke; // calls listeners when triggered.

    ///<summary>Trigger the event</summary>
    public void Invoke(int value)
    {
        if (OnInvoke == null) return; // no listeners
        this.value = value;
        OnInvoke(value);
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