using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Eggs/Preset")]
    public class EggPresetSO : ScriptableObject
    {
        [SerializeField] RaritySO rarity;
        [SerializeField] GameObject prefab;
        [SerializeField] int minTime;
        public RaritySO Rarity => rarity;
        public GameObject Prefab => prefab;
        public int MinTime => minTime;
    }
}
