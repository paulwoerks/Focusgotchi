using UnityEngine;
using Game.Data;
using Game.Management;

namespace Game.Levels
{
    public class EggBackgroundApplier : MonoBehaviour
    {
        [SerializeField] SessionSO session;
        [Header("Listening to ...")]
        [SerializeField] VoidEventSO OnFinishBreeding;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnBackgroundSetTransition;

        private void OnEnable()
        {
            OnFinishBreeding.Subscribe(SetBackground, this);
        }

        private void OnDisable()
        {
            OnFinishBreeding.Unsubscribe(SetBackground, this);
        }

        void SetBackground()
        {
            OnBackgroundSetTransition?.Invoke(session.Egg.Rarity.Name);
        }
    }
}
