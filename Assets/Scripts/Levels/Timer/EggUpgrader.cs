using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using Sirenix.OdinInspector;
using Game.Management;

namespace Game
{
    public class EggUpgrader : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Stats")]
        [SerializeField] int chance = 5;
        int currentChance;

        [Title("References")]
        [SerializeField] FocusSO focus;

        [Header("Broadcasting on ...")]
        [SerializeField] VoidEventSO OnUpgrade;
        [SerializeField] VoidEventSO OnHatchable;
        [SerializeField] VoidEventSO OnHatch;
        [SerializeField] UnityEvent OnHatched;

        [Header("Vibrations")]
        [SerializeField] VoidEventSO OnVibrate_Pop;
        [SerializeField] VoidEventSO OnVibrate_Default;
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
            int slots = focus.Slots;

            if (taps < slots)
            {
                Upgrade();
                if (taps == slots - 1) OnHatchable?.Invoke();
            }
            else if (taps == slots) StartCoroutine(Hatch());
            else return;
            taps += 1;
        }

        void Upgrade()
        {
            bool isRarityUpgrade = currentChance >= Random.Range(0, 100);

            if (isRarityUpgrade)
            {
                focus.OnUpgradeRarity();
                currentChance = 0;
            }
            else
            {
                currentChance += chance;
            }
            OnUpgrade?.Invoke();
            OnVibrate_Pop.Invoke();
            if (debug) Debug.Log("Upgrade: " + isRarityUpgrade);
        }

        IEnumerator Hatch()
        {
            OnHatch?.Invoke();
            yield return new WaitForSeconds(1.8f);
            OnHatched?.Invoke();
            OnVibrate_Default.Invoke();
        }
    }
}
