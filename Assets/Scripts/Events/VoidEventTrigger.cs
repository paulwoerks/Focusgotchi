using UnityEngine;

namespace Game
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