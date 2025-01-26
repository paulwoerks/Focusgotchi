using UnityEngine;

namespace Game.Data
{
    public class PresetsDB : MonoBehaviour
    {
        [SerializeField] RaritiesDB rarityDB;
        [SerializeField] EggsDB eggDB;
        [SerializeField] MonstersDB monsterDB;
        [SerializeField] GradientsDB gradientsDB;
        [SerializeField] SessionSO session;

        public RaritiesDB Rarities => rarityDB;
        public EggsDB Eggs => eggDB;
        public MonstersDB Monsters => monsterDB;
        public GradientsDB Gradients => gradientsDB;
        public SessionSO Session => session;
    }
}
