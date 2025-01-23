using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using Sirenix.OdinInspector;
using Game.Management;
using Game.Data;

namespace Game
{
    public class EggUpgrader : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Stats")]
        [SerializeField] int chance = 5;
        int currentChance;

        [Title("References")]
        [SerializeField] EggSO focus;

        [Header("Broadcasting on ...")]
        [SerializeField] VoidEventSO OnUpgrade;
        [SerializeField] VoidEventSO OnHatchable;
        [SerializeField] VoidEventSO OnHatch;
        [SerializeField] UnityEvent OnHatched;

        [Header("Vibrations")]
        [SerializeField] UnityEvent OnVibrate_Light;
        int taps;

        void OnEnable()
        {
            Singleton.InputReader.OnPrimaryUp += Tap;
        }

        void OnDisable()
        {
            Singleton.InputReader.OnPrimaryUp -= Tap;
        }

        void Tap()
        {
            int slots = focus.UpgradeSlots;

            if (taps < slots)
            {
                UpgradeRarity();
                if (taps == slots - 1) OnHatchable?.Invoke();
            }
            else if (taps == slots) StartCoroutine(Hatch());
            else return;
            taps += 1;
        }

        void UpgradeRarity()
        {
            bool isRarityUpgrade = currentChance >= Random.Range(0, 100);
            RarityPresetSO nextRarity = Singleton.PresetsDB.Rarities.GetNext(focus.EggType.RarityPreset);

            if (isRarityUpgrade && nextRarity != null)
            {
                EggPresetSO egg = Singleton.PresetsDB.Eggs.GetPreset(nextRarity);
                focus.SetType(egg);
                currentChance = 0;
            }
            else
            {
                currentChance += chance;
            }
            OnUpgrade?.Invoke();
            OnVibrate_Light.Invoke();
            if (debug) Debug.Log("Upgrade: " + isRarityUpgrade);
        }

        IEnumerator Hatch()
        {
            OnHatch?.Invoke();
            yield return new WaitForSeconds(2.2f);
            OnHatched?.Invoke();
        }
    }
}
