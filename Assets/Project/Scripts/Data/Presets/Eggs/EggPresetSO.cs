using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Eggs/Preset")]
    public class EggPresetSO : ScriptableObject
    {
        [SerializeField] RaritySO rarity;
        [SerializeField] GameObject visual;
        [SerializeField] int minTime;
        public RaritySO Rarity => rarity;
        public GameObject Visual => visual;
        public int MinTime => minTime;
    }
}
