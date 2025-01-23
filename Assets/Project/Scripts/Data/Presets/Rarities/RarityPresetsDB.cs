using Game;
using UnityEngine;

[System.Serializable]
public class RarityPresetsDB
{
    [SerializeField] public RarityPresetSO[] presets;

    public bool IsHighestRarity(RarityPresetSO currentRarity) => GetNext(currentRarity) == null;

    public RarityPresetSO GetRarity(int index)
    {
        if (index < 0 || index >= presets.Length) return null;

        return presets[index];
    }

    public RarityPresetSO GetNext(RarityPresetSO rarityPreset)
    {
        for (int i = 0; i < presets.Length - 1; i++)
        {
            if (presets[i] == rarityPreset)
                return presets[i + 1];
        }
        return null;
    }
}
