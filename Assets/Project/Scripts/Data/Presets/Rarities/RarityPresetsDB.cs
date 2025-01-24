using Game;
using UnityEngine;

[System.Serializable]
public class RarityPresetsDB
{
    [SerializeField] public RarityPresetSO[] presets;

    public bool IsHighestRarity(RarityPresetSO preset)
    {
        return presets[presets.Length - 2] == preset;
    }

    public RarityPresetSO GetHigherRarity(RarityPresetSO preset)
    {
        for (int i = 0; i < presets.Length - 1; i++)
        {
            if (preset == presets[i])
            {
                return presets[i + 1];
            }
        }
        Debug.LogError(preset.Name + " is already highest rarity.");
        return null;
    }

    public RarityPresetSO GetRarity(int index)
    {
        if (index < 0 || index >= presets.Length) return null;

        return presets[index];
    }
}
