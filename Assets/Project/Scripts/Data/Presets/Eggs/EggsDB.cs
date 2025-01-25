using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Eggs/Database")]
    public class EggsDB : ScriptableObject
    {
        [SerializeField] bool debug;
        [SerializeField] EggPresetSO[] presets;

        public EggPresetSO GetEgg(RaritySO rarity)
        {
            if (presets == null || presets.Length == 0)
            {
                Debug.LogWarning("EggDB presets are not initialized or empty.");
                return null;
            }

            foreach (EggPresetSO preset in presets)
            {
                if (preset.Rarity == rarity)
                    return preset;
            }

            Debug.LogWarning("No preset with rarity " + rarity.name + " found.");
            return null;
        }

        public EggPresetSO GetEgg(int time)
        {
            if (presets == null || presets.Length == 0)
            {
                Debug.LogWarning("EggDB presets are not initialized or empty.");
                return null;
            }

            for (int i = 0; i < presets.Length; i++)
            {
                if (debug) Debug.Log($"Checking preset: {presets[i].name} with MinTime = {presets[i].MinTime}");

                if (i == presets.Length - 1 || (time >= presets[i].MinTime && time < presets[i + 1].MinTime))
                {
                    return presets[i];
                }
            }

            Debug.LogWarning("No suitable preset found for the given time: " + time);
            return null;
        }
    }
}