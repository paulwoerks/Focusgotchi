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
        [SerializeField] protected int currentLuck;
        [Header("Stats")]
        [SerializeField] int luckUpgradeAmount = 5;
        [SerializeField] SuccessChanceCalculator rarityUpgrade;
        [SerializeField] SuccessChanceCalculator stageUpgrade;
        [SerializeField] SuccessChanceCalculator countUpgrade;

        [Title("References")]
        [SerializeField] EggSizeUpgrader eggSizeUpgrader;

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
            Singleton.Database.Session.Egg.SetMonsterAmount(1);
            Singleton.Database.Session.Egg.SetSize(0);
            ResetLuck();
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
        [Title("Debug Actions")]
        [Button("Reset Luck")]
        void ResetLuck()
        {
            currentLuck = 0;
            if (debug) Debug.Log($"Luck reset to {currentLuck}.");
        }

        void OnTap()
        {
            int tapsLeft = Singleton.Database.Session.Egg.UpgradeSlots - tapsPerformed;
            tapsPerformed++;

            switch (tapsLeft)
            {
                case > 1:
                    Upgrade();
                    OnUpgrade?.Invoke();
                    break;
                case 1:
                    Upgrade();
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
        [Button("Upgrade Random")]
        void Upgrade()
        {
            bool isHighestRarity = Singleton.Database.Rarities.IsHighestRarity(Singleton.Database.Session.Egg.Rarity);

            if (!isHighestRarity && rarityUpgrade.IsSuccess(currentLuck))
            {
                UpgradeRarity();
                if (debug) Debug.Log("Upgrade Rarity!");
            }
            else if (Singleton.Database.Session.Egg.Size < 2 && stageUpgrade.IsSuccess(currentLuck))
            {
                UpgradeSize();
                if (debug) Debug.Log("Upgrade Size!");
            }
            else if (countUpgrade.IsSuccess(currentLuck))
            {
                UpgradeMonsterCount(1);
                if (debug) Debug.Log("Upgrade MonsterCount!");
            }
            else
            {
                UpgradeLuck();
                if (debug) Debug.Log($"Luck +{luckUpgradeAmount} = {currentLuck}");
            }
            OnVibrate_Light.Invoke();
        }
        [Button("Upgrade Rarity")]
        void UpgradeRarity()
        {
            RaritySO upgradedRarity = Singleton.Database.Rarities.GetHigherRarity(Singleton.Database.Session.Egg.Rarity);
            EggPresetSO upgradedEggType = Singleton.Database.Eggs.GetEgg(upgradedRarity);
            Singleton.Database.Session.SetPreset(upgradedEggType);
            ResetLuck();
        }
        [Button("Upgrade Size")]
        void UpgradeSize()
        {
            Singleton.Database.Session.Egg.AddSize();
            eggSizeUpgrader.UpgradeEggSize(Singleton.Database.Session.Egg.Size);
        }

        [Button("Upgrade Monster Count")]
        void UpgradeMonsterCount(int addAmount)
        {
            Singleton.Database.Session.Egg.AddMonsterCount(addAmount);
        }

        [Button("Upgrade Luck")]
        void UpgradeLuck()
        {
            currentLuck += luckUpgradeAmount;
        }

        IEnumerator Hatch()
        {
            OnHatchStart?.Invoke();
            yield return new WaitForSeconds(2.2f);
            OnHatchEnd?.Invoke();
        }
    }
}
