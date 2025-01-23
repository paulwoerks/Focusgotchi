using System.Collections.Generic;
using Game;
using UnityEngine;

[System.Serializable]
public class MonsterPresetsDB
{
    [SerializeField] MonsterPresetSO[] monsterPresets;

    public MonsterPresetSO GetRandom()
    {
        int index = Random.Range(0, monsterPresets.Length);
        return monsterPresets[index];
    }

    public MonsterPresetSO GetRandom(RarityPresetSO byRarity)
    {
        List<MonsterPresetSO> validMonsters = new();
        foreach (MonsterPresetSO monster in monsterPresets)
        {
            if (monster.Rarity.Equals(byRarity))
                validMonsters.Add(monster);
        }
        int index = Random.Range(0, validMonsters.Count);

        return validMonsters[index];
    }
}
