using System.Collections.Generic;
using Game;
using UnityEngine;

[System.Serializable]
public class MonsterDB
{
    [SerializeField] MonsterSO[] monsterPresets;

    public MonsterSO GetRandom()
    {
        int index = Random.Range(0, monsterPresets.Length);
        return monsterPresets[index];
    }

    public MonsterSO GetRandom(RarityPresetSO byRarity)
    {
        List<MonsterSO> validMonsters = new();
        foreach (MonsterSO monster in monsterPresets)
        {
            if (monster.Rarity.Equals(byRarity))
                validMonsters.Add(monster);
        }
        int index = Random.Range(0, validMonsters.Count);

        return validMonsters[index];
    }
}
