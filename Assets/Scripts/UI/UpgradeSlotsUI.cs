using System;
using UnityEngine;

namespace Game
{
    public class UpgradeSlotsUI : MonoBehaviour
    {
        [SerializeField] GameObject[] slotsUI;

        public GameObject[] SlotsUI => slotsUI;

        [Header("Listening to ...")]
        [SerializeField] StringEventSO OnRaritySet;
        [SerializeField] IntEventSO OnEggSlotsSet;
        [SerializeField] IntEventSO OnEggSlotClaimed;

        [SerializeField] bool startClaimable = false;

        void Awake()
        {
            UpdateCount(OnEggSlotsSet.Value);
        }
        private void OnEnable()
        {
            OnEggSlotsSet.Subscribe(UpdateCount, gameObject);
            OnEggSlotClaimed.Subscribe(UpdateSlotClaimed, gameObject);
            OnRaritySet.Subscribe(SetCount, gameObject);
        }

        private void OnDisable()
        {
            OnEggSlotsSet.Unsubscribe(UpdateCount, gameObject);
            OnEggSlotClaimed.Unsubscribe(UpdateSlotClaimed, gameObject);
        }

        void Start()
        {
            if (startClaimable) UpdateSlotClaimed(0);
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

        public void UpdateCount(int enchantments)
        {
            for (int i = 0; i < slotsUI.Length; i++)
            {
                bool active = i < enchantments;
                GameObject slot = slotsUI[i];

                bool wasActive = slot.activeSelf;
                slot.SetActive(active);
                if (!wasActive)
                {
                    slot.GetComponent<UpgradeSlotUI>().SetPreview();
                }
            }
        }

        public void UpdateSlotClaimed(int nextToClaimIndex)
        {
            for (int i = 0; i < OnEggSlotsSet.Value; i++)
            {
                UpgradeSlotUI slotUI = slotsUI[i].GetComponent<UpgradeSlotUI>();

                if (i < nextToClaimIndex)
                {
                    slotUI.SetClaimed();
                }
                else if (i == nextToClaimIndex)
                {
                    slotUI.SetNextToClaim();
                }
                else if (i > nextToClaimIndex)
                {
                    slotUI.SetStateClaimable();
                }
            }
        }
    }
}
