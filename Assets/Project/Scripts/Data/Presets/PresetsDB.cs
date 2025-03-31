using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Presets DB")]
    public class PresetsDB : ScriptableObject
    {
        [SerializeField] RaritiesDB raritiesDB;
        [SerializeField] EggsDB eggsDB;
        [SerializeField] MonstersDB monstersDB;
        [SerializeField] GradientsDB gradientsDB;

        public RaritiesDB Rarities => raritiesDB;
        public EggsDB Eggs => eggsDB;
        public MonstersDB Monsters => monstersDB;
        public GradientsDB Gradients => gradientsDB;
    }
}
