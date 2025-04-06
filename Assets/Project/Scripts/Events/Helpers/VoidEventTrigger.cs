using UnityEngine;

namespace Game.Events
{
    public class VoidEventTrigger : MonoBehaviour
    {
        [SerializeField] VoidEventSO OnClick;

        public void Invoke()
        {
            OnClick?.Invoke();
        }
    }
}