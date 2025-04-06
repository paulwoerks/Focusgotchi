using UnityEngine;
using Game.Events;

namespace Game
{
    public class UpgradeSlotsUI : MonoBehaviour
    {
        [SerializeField] GameObject[] slotsUI;

        public GameObject[] SlotsUI => slotsUI;

        [Header("Listening to ...")]
        [SerializeField] StringEventSO OnRaritySet;
        [SerializeField] IntEventSO OnEggSlotsSet;
        [SerializeField] VoidEventSO OnUpgradeSlot;

        [SerializeField] bool startClaimable = false;

        int claimed = -1;

        void Awake()
        {
            UpdateSlots(OnEggSlotsSet.Value);
        }
        private void OnEnable()
        {
            OnEggSlotsSet.Subscribe(UpdateSlots, gameObject);
            OnUpgradeSlot.Subscribe(UpdateClaimed, gameObject);
            OnRaritySet.Subscribe(SetCount, gameObject);
        }

        private void OnDisable()
        {
            OnEggSlotsSet.Unsubscribe(UpdateSlots, gameObject);
            OnUpgradeSlot.Unsubscribe(UpdateClaimed, gameObject);
            OnRaritySet.Unsubscribe(SetCount, gameObject);
        }

        void Start()
        {
            if (startClaimable) UpdateClaimed();
        }

        void SetCount(string _)
        {
            for (int i = 0; i < slotsUI.Length; i++)
            {
                bool active = i < OnEggSlotsSet.Value;
                GameObject slot = slotsUI[i];

                slot.SetActive(active);
                slot.GetComponent<UpgradeSlotUI>().SetPreview();
            }
        }

        public void UpdateSlots(int slots)
        {
            for (int i = 0; i < slotsUI.Length; i++)
            {
                bool active = i < slots;
                GameObject slot = slotsUI[i];

                bool wasActive = slot.activeSelf;
                slot.SetActive(active);
                if (!wasActive)
                {
                    slot.GetComponent<UpgradeSlotUI>().SetPreview();
                }
            }
        }

        public void UpdateClaimed()
        {
            claimed += 1;
            for (int i = 0; i < OnEggSlotsSet.Value; i++)
            {
                UpgradeSlotUI slotUI = slotsUI[i].GetComponent<UpgradeSlotUI>();

                if (i < claimed)
                {
                    slotUI.SetClaimed();
                }
                else if (i == claimed)
                {
                    slotUI.SetNextToClaim();
                }
                else if (i > claimed)
                {
                    slotUI.SetStateClaimable();
                }
            }
        }
    }
}
