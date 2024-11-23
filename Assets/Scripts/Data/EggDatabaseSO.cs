using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Data/Database/Eggs")]
    public class EggDatabaseSO : ScriptableObject
    {
        [SerializeField] bool debug;
        [SerializeField] EggPreset[] types;

        public Rarity GetRarity(int startTime, bool debug = false)
        {
            int minutes = startTime / 60; // Convert to Minutes
            for (int i = types.Length - 1; i > 0; i--)
            {
                Debug.Log(i);
                EggPreset preset = types[i];
                if (minutes < preset.minTime) continue;

                if (this.debug || debug) Debug.Log($"Rarity found: {preset.rarity} with {minutes} minutes.");

                return preset.rarity;
            }
            Debug.LogWarning($"{minutes} is out of range of Rarities");
            return 0;
        }

        public EggPreset GetPreset(Rarity rarity, bool debug = false)
        {
            if (debug || this.debug) Debug.Log($"Preset: {types[(int)rarity].rarity}");
            return types[(int)rarity];
        }
    }
}
