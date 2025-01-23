using UnityEngine;
using Game.Data;

namespace Game
{
    public class EggBackgroundApplier : MonoBehaviour
    {
        [SerializeField] EggSO egg;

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
            OnBackgroundSetTransition?.Invoke(egg.EggType.RarityPreset.Rarity.ToString());
        }
    }
}
