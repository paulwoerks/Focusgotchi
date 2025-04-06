using UnityEngine;
using UnityEngine.Events;

namespace Game.Events
{
    public class VoidEventAction : MonoBehaviour
    {
        [Header("Listening to ...")]
        [SerializeField] VoidEventSO OnEvent;

        [Header("Trigger")]
        [SerializeField] UnityEvent Action;
        private void OnEnable()
        {
            OnEvent.Subscribe(Action.Invoke, this);
        }

        private void OnDisable()
        {
            OnEvent.Unsubscribe(Action.Invoke, this);
        }
    }
}
