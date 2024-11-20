using UnityEngine;
using UnityEngine.Events;
using System.Collections;

namespace Game
{
    public class EggUpgrader : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Stats")]
        [SerializeField] int chance = 5;
        int currentChance;

        [Header("Listening to ...")]
        [SerializeField] IntEventSO OnSlotsSet;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnEggRaritySet;
        [SerializeField] IntEventSO OnUpgrade;
        [SerializeField] UnityEvent OnLastUpgrade;
        [SerializeField] VoidEventSO OnHatch;
        [SerializeField] UnityEvent OnHatched;
        int slots;
        int upgraded;

        void Awake()
        {
            slots = OnSlotsSet.Value;
        }

        public void TapEgg()
        {
            if (upgraded > slots) return;
            upgraded += 1;
            if (upgraded > slots) StartCoroutine(Hatch());
            else OnUpgrade?.Invoke(upgraded);
            if (upgraded == slots) OnLastUpgrade.Invoke();
        }

        void Upgrade()
        {
            if (upgraded > slots) return;
            if (upgraded == slots) StartCoroutine(Hatch());

            bool isRarityUpgrade = currentChance >= Random.Range(0, 100);

            if (isRarityUpgrade)
            {
                // Upgrade Rarity
                OnUpgrade?.Invoke(1);
            }
            else
            {
                currentChance += chance;
                OnUpgrade?.Invoke(1);
            }
            upgraded += 1;
            if (debug) Debug.Log("Upgrade: " + isRarityUpgrade);
        }

        IEnumerator Hatch()
        {
            OnHatch?.Invoke();
            yield return new WaitForSeconds(1.8f);
            OnHatched?.Invoke();
        }
    }
}
