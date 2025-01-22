using System.Collections.Generic;
using UnityEngine;

/// <summary>Base Class of SO Channels. Functions like a Radio. Objects can Subscribe / Unsubscribe to channels and send stuff</summary>
public abstract class BaseEventSO : ScriptableObject
{
    public bool debug = false;
    public Subscribers subscribers = new();

    void OnDisable()
    {
        subscribers.Clear();
    }

    public virtual void Subscribe(object subscriber)
    {
        if (subscriber == null)
            return;

        if (subscriber.GetType().Equals(typeof(GameObject)))
        {
            subscribers.GameObjects.Add((GameObject)subscriber);
        }

        else if (subscriber.GetType().Equals(typeof(ScriptableObject)))
        {
            subscribers.ScriptableObjects.Add((ScriptableObject)subscriber);
        }
    }
    public virtual void Unsubscribe(object subscriber)
    {
        if (subscriber == null)
            return;

        if (subscriber.GetType().Equals(typeof(GameObject)))
        {
            subscribers.GameObjects.Remove((GameObject)subscriber);
        }

        else if (subscriber.GetType().Equals(typeof(ScriptableObject)))
        {
            subscribers.ScriptableObjects.Remove((ScriptableObject)subscriber);
        }
    }

    [System.Serializable]
    public class Subscribers
    {
        public List<GameObject> GameObjects = new();
        public List<ScriptableObject> ScriptableObjects = new();

        public void Clear()
        {
            GameObjects.Clear();
            ScriptableObjects.Clear();
        }
    }
}