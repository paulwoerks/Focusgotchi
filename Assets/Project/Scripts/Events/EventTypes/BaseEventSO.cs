using System.Collections.Generic;
using UnityEngine;

public abstract class BaseEventSO : ScriptableObject
{
    public bool debug = false;
    private readonly List<object> subscribers = new();

#if UNITY_EDITOR
    private void OnDisable()
    {
        ClearSubscribers();
    }
#endif

    public virtual void Subscribe(object subscriber)
    {
        if (subscriber == null || subscribers.Contains(subscriber)) return;
        subscribers.Add(subscriber);
    }

    public virtual void Unsubscribe(object subscriber)
    {
        if (subscriber == null) return;
        subscribers.Remove(subscriber);
    }

    protected void RaiseEvent()
    {
        for (int i = subscribers.Count - 1; i >= 0; i--)
        {
            if (subscribers[i] == null)
            {
                subscribers.RemoveAt(i);
                continue;
            }

            // hier kannst du zb per Interface Cast oder UnityEvent aufrufen
        }

        if (debug)
            Debug.Log($"{name} Event Raised with {subscribers.Count} subscribers.");
    }

    private void ClearSubscribers()
    {
        subscribers.Clear();
    }
}