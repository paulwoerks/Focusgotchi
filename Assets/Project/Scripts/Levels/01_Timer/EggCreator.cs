using Game.Data;
using Game.Management;
using UnityEngine;

namespace Game.Levels.Timer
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
            EggPresetSO newEggType = Singleton.PresetsDB.Eggs.GetPreset(minutes);
            currentEgg.SetType(newEggType);

            int upgradeSlots = baseSlots + (minutes - currentEgg.EggType.MinTime) / slotIntervalInMinutes;
            currentEgg.SetUpgradeSlots(upgradeSlots);
        }
    }

}