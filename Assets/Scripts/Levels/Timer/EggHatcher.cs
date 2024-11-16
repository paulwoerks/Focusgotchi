using UnityEngine;
using System.Collections;

namespace Game
{
    public class EggHatcher : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Stats")]
        [SerializeField] int slotsActive = 0;

        [Header("Listening to ...")]
        [SerializeField] IntEventSO OnEggSlotsSet;

        [Header("Broadcasting on ...")]
        [SerializeField] IntEventSO OnEggUpgrade;
        [SerializeField] VoidEventSO OnEggHatchStart;
        [SerializeField] VoidEventSO OnEggHatchEnd;

        private void OnEnable()
        {
            OnEggSlotsSet.Subscribe(SetSlots, this);
        }

        private void OnDisable()
        {
            OnEggSlotsSet.Unsubscribe(SetSlots, this);
        }

        public void TapEgg()
        {
            if (debug) Debug.Log("Egg tapped");
            int slots = OnEggSlotsSet.Value;
            if (slotsActive > slots) return;

            slotsActive += 1;

            if (slotsActive > slots) StartCoroutine(Hatch());
            else OnEggUpgrade?.Invoke(slotsActive);
        }

        void SetSlots(int slots)
        {
            slotsActive = slots;
        }

        IEnumerator Hatch()
        {
            OnEggHatchStart?.Invoke();
            yield return new WaitForSeconds(1.8f);
            OnEggHatchEnd?.Invoke();
        }
    }
}
