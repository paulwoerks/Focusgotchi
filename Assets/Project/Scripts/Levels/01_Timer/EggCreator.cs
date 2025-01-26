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

        public void OnStartTimeChanged(int minutes)
        {
            if (debug) Debug.Log("Start Time set to " + minutes + " minutes");
            EggPresetSO newEggType = Singleton.Database.Eggs.GetEgg(minutes);
            Singleton.Database.Session.SetPreset(newEggType);
            Singleton.Database.Session.SetDuration(minutes);
            int upgradeSlots = baseSlots + (minutes - Singleton.Database.Session.Egg.MinTime) / slotIntervalInMinutes;
            Singleton.Database.Session.SetUpgradeSlots(upgradeSlots);
        }
    }

}