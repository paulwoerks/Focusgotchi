using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    [System.Serializable]
    public class MonsterPresetsDB
    {
        [SerializeField] MonsterPresetSO[] monsterPresets;

        public MonsterPresetSO GetRandom()
        {
            int index = Random.Range(0, monsterPresets.Length);
            return monsterPresets[index];
        }

        public MonsterPresetSO GetMonsterWithRarity(RarityPresetSO byRarity)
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

        public MonsterPresetSO GetByUDID(string UDID)
        {
            foreach (MonsterPresetSO preset in monsterPresets)
            {
                if (preset.UDID == UDID)
                {
                    return preset;
                }
            }
            Debug.LogError("No monster with UDID " + UDID + "found");
            return null;
        }
    }
}
