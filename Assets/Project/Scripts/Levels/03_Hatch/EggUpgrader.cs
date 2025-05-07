using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using Sirenix.OdinInspector;
using Game.Data;
using Game.Events;
using Game.Services.Input;
using TMPro;

namespace Game.Levels.Hatch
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
        [SerializeField] TextMeshProUGUI upgradeText;
        [SerializeField] InputReader inputReader;
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] SessionSO session;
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
            session.Egg.SetMonsterAmount(1);
            session.Egg.SetSize(0);
            ResetLuck();
            tapsPerformed = 0;
        }

        void OnEnable()
        {
            inputReader.PrimaryUpEvent += OnTap;
        }

        void OnDisable()
        {
            inputReader.PrimaryUpEvent -= OnTap;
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
            int tapsLeft = session.Egg.UpgradeSlots - tapsPerformed;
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
                    if (debug) Debug.LogWarning("Unexpected tapsLeft value: " + tapsLeft);
                    break;
            }
        }
        [Button("Upgrade Random")]
        void Upgrade()
        {
            bool isHighestRarity = presetsDB.Rarities.IsHighestRarity(session.Egg.Rarity);

            if (!isHighestRarity && rarityUpgrade.IsSuccess(currentLuck))
            {
                UpgradeRarity();
                if (debug) Debug.Log("Upgrade Rarity!");
            }
            else if (session.Egg.Size < 2 && stageUpgrade.IsSuccess(currentLuck))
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
            RaritySO upgradedRarity = presetsDB.Rarities.GetHigherRarity(session.Egg.Rarity);
            EggPresetSO upgradedEggType = presetsDB.Eggs.GetEgg(upgradedRarity);
            session.SetPreset(upgradedEggType);
            upgradeText.SetText("+ Rarity");
            ResetLuck();
        }
        [Button("Upgrade Size")]
        void UpgradeSize()
        {
            session.Egg.AddSize();
            eggSizeUpgrader.UpgradeEggSize(session.Egg.Size);
            upgradeText.SetText("+ Size");
        }

        [Button("Upgrade Monster Count")]
        void UpgradeMonsterCount(int addAmount)
        {
            session.Egg.AddMonsterCount(addAmount);
            upgradeText.SetText($"+ {addAmount}");
        }

        [Button("Upgrade Luck")]
        void UpgradeLuck()
        {
            currentLuck += luckUpgradeAmount;
            upgradeText.SetText($"+ {luckUpgradeAmount}% luck");
        }

        IEnumerator Hatch()
        {
            upgradeText.SetText("");
            OnHatchStart?.Invoke();
            yield return new WaitForSeconds(2.2f);
            OnHatchEnd?.Invoke();
        }
    }
}
