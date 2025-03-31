using Game.Data;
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
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] SessionSO session;

        public void OnStartTimeChanged(int minutes)
        {
            if (debug) Debug.Log("Start Time set to " + minutes + " minutes");
            EggPresetSO newEggType = presetsDB.Eggs.GetEgg(minutes);
            session.SetPreset(newEggType);
            session.SetDuration(minutes);
            int upgradeSlots = baseSlots + (minutes - session.Egg.MinTime) / slotIntervalInMinutes;
            session.SetUpgradeSlots(upgradeSlots);
        }
    }

}