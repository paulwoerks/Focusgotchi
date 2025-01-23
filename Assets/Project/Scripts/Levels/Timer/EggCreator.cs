using Game.Data;
using Game.Management;
using UnityEngine;

namespace Game
{
    public class EggCreator : MonoBehaviour
    {
        [SerializeField] bool debug;

        [Header("Settings")]
        [SerializeField] int baseSlots = 1;
        [SerializeField] int slotIntervalInMinutes = 5;

        [Header("References")]
        [SerializeField] EggSO currentEgg;

        public void OnStartTimeChanged(int minutes)
        {
            if (debug) Debug.Log("Start Time set to " + minutes + " minutes");

            currentEgg.SetType(GetEgg(minutes));
            currentEgg.SetUpgradeSlots(CalculateSlots(minutes));
        }

        EggPresetSO GetEgg(int minutes)
        {
            return Singleton.PresetsDB.Eggs.GetPreset(minutes);
        }

        int CalculateSlots(int minutes)
        {
            // 3 + (15-5)
            return baseSlots + (minutes - currentEgg.EggType.MinTime) / slotIntervalInMinutes;
        }
    }

}