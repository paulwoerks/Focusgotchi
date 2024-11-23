using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using Sirenix.OdinInspector;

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
        [SerializeField] VoidEventSO OnHatch;
        [SerializeField] UnityEvent OnHatched;
        int upgraded;

        void Upgrade()
        {
            if (upgraded > focus.Slots) return;
            if (upgraded == focus.Slots) StartCoroutine(Hatch());

            bool isRarityUpgrade = currentChance >= Random.Range(0, 100);

            if (isRarityUpgrade)
            {
                focus.OnUpgradeRarity();
            }
            else
            {
                currentChance += chance;
            }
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
