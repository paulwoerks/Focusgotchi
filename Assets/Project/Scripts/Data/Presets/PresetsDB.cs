using UnityEngine;

namespace Game.Data
{
    public class PresetsDB : MonoBehaviour
    {
        [SerializeField] RarityPresetsDB rarityDB;
        [SerializeField] EggPresetsDB eggDB;
        [SerializeField] MonsterPresetsDB monsterDB;

        public RarityPresetsDB Rarities => rarityDB;
        public EggPresetsDB Eggs => eggDB;
        public MonsterPresetsDB Monsters => monsterDB;
    }
}
