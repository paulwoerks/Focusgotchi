using UnityEngine;
using UnityEngine.Events;

namespace Game
{
    [ExecuteInEditMode]
    public class OnEnableAction : MonoBehaviour
    {
        [SerializeField] UnityEvent OnEnableEvent;
        [SerializeField] UnityEvent OnDisableEvent;

        public void OnEnable()
        {
            OnEnableEvent?.Invoke();
        }

        public void OnDisable()
        {
            OnDisableEvent?.Invoke();
        }
    }
}
