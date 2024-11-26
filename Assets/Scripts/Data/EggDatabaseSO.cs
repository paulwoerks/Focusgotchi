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
            for (int i = types.Length - 1; i >= 0; i--)
            {
                EggPreset preset = types[i];
                if (minutes < preset.MinTime) continue;

                if (this.debug || debug) Debug.Log($"Rarity found: {preset.Rarity} with {minutes} minutes.");

                return preset.Rarity;
            }
            Debug.LogWarning($"{minutes} Min. is out of range of any of the {types.Length} Rarities");
            return 0;
        }

        public EggPreset GetPreset(Rarity rarity, bool debug = false)
        {
            if (debug || this.debug) Debug.Log($"Preset: {types[(int)rarity].Rarity}");
            return types[(int)rarity];
        }
    }
}
