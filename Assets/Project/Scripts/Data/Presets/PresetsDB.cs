using UnityEngine;

namespace Game.Data
{
    public class PresetsDB : MonoBehaviour
    {
        [SerializeField] RaritiesDB rarityDB;
        [SerializeField] EggsDB eggDB;
        [SerializeField] MonstersDB monsterDB;

        public RaritiesDB Rarities => rarityDB;
        public EggsDB Eggs => eggDB;
        public MonstersDB Monsters => monsterDB;
    }
}
