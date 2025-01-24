using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using Sirenix.OdinInspector;
using Game.Management;
using Game.Data;

namespace Game.Levels.Focus
{
    public class EggUpgrader : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Stats")]
        [SerializeField] SuccessChanceCalculator rarityUpgrade;
        [SerializeField] SuccessChanceCalculator countUpgrade;

        [Title("References")]
        [SerializeField] EggSO egg;

        [Header("Broadcasting on ...")]
        [SerializeField] VoidEventSO OnUpgrade;
        [SerializeField] VoidEventSO OnUpgradeEnd;
        [SerializeField] VoidEventSO OnHatchStart;
        [SerializeField] UnityEvent OnHatchEnd;

        [Header("Vibrations")]
        [SerializeField] UnityEvent OnVibrate_Light;
        int tapsPerformed;

        void Awake()
        {
            egg.SetMonsterCount(1);
            tapsPerformed = 0;
        }

        void OnEnable()
        {
            Singleton.InputReader.OnPrimaryUp += OnTap;
        }

        void OnDisable()
        {
            Singleton.InputReader.OnPrimaryUp -= OnTap;
        }

        void OnTap()
        {
            int tapsLeft = egg.UpgradeSlots - tapsPerformed;
            tapsPerformed++;

            switch (tapsLeft)
            {
                case > 1:
                    Upgrade();
                    OnUpgrade?.Invoke();
                    break;
                case 1:
                    OnUpgradeEnd?.Invoke();
                    break;
                case 0:
                    StartCoroutine(Hatch());
                    break;
                default:
                    Debug.LogWarning("Unexpected tapsLeft value: " + tapsLeft);
                    break;
            }
        }

        void Upgrade()
        {
            bool isHighestRarity = Singleton.PresetsDB.Rarities.IsHighestRarity(egg.EggType.Rarity);

            if (!isHighestRarity && rarityUpgrade.IsSuccess(0))
            {
                UpgradeRarity();
            }
            else if (countUpgrade.IsSuccess(0))
            {
                UpgradeMonsterCount(1);
            }
            // else no upgrade
            OnVibrate_Light.Invoke();
        }

        void UpgradeRarity()
        {
            // Code
            RarityPresetSO upgradedRarity = Singleton.PresetsDB.Rarities.GetHigherRarity(egg.EggType.Rarity);
            EggPresetSO upgradedEggType = Singleton.PresetsDB.Eggs.GetPreset(upgradedRarity);
            egg.SetType(upgradedEggType);
        }

        void UpgradeMonsterCount(int addAmount)
        {
            egg.AddMonsterCount(addAmount);
        }

        IEnumerator Hatch()
        {
            OnHatchStart?.Invoke();
            yield return new WaitForSeconds(2.2f);
            OnHatchEnd?.Invoke();
        }
    }
}
