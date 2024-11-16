using UnityEngine;

namespace Game
{
    public class EggCreator : MonoBehaviour
    {
        [SerializeField] EggIndexSO eggIndex;

        [SerializeField] EggSO egg;

        [Header("Listening to ...")]
        [SerializeField] IntEventSO OnTimerSet;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnEggTypeSet;
        [SerializeField] IntEventSO OnEggSlotsSet;

        private void OnEnable()
        {
            OnTimerSet.Subscribe(UpdateEgg, this);
            egg.SetType(null);
        }

        private void OnDisable()
        {
            OnTimerSet.Unsubscribe(UpdateEgg, this);
        }

        void UpdateEgg(int startTime)
        {
            EggType newType = eggIndex.GetByStartTime(startTime);
            bool isNewType = egg.Type == null || !egg.Type.Equals(newType);

            if (isNewType)
            {
                egg.SetType(newType);
                OnEggTypeSet?.Invoke(egg.Type.rarity.ToString());
            }

            int interval = 5;
            int upgradeSlots = 1 + (startTime - egg.Type.minTime) / interval;
            egg.SetUpgradeSlots(upgradeSlots);

            OnEggSlotsSet?.Invoke(upgradeSlots);


        }
    }
}
