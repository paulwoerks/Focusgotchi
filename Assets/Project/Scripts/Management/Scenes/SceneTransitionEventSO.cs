using UnityEngine;
using System;

namespace Game.Management.Scenes
{
    [CreateAssetMenu(menuName = "Events/Scene Transition Event")]
    public class SceneTransitionEventSO : BaseEventSO
    {
        [SerializeField] SceneTransition value;

        public SceneTransition Value => value;

        public event Action<SceneTransition> OnInvoke; // calls listeners when triggered.

        ///<summary>Trigger the event</summary>
        public void Invoke()
        {
            if (OnInvoke == null) return;
            OnInvoke(value);
        }

        public void Subscribe(Action<SceneTransition> call, object subscriber)
        {
            OnInvoke += call;
            base.Subscribe(subscriber);
        }

        public void Unsubscribe(Action<SceneTransition> call, object subscriber)
        {
            OnInvoke -= call;
            base.Unsubscribe(subscriber);
        }
    }
}
