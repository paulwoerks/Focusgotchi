using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Egg Preset")]
    public class EggPresetSO : ScriptableObject
    {
        [SerializeField] RarityPresetSO rarity;
        [SerializeField] GameObject visual;
        [SerializeField] int minTime;
        public RarityPresetSO RarityPreset => rarity;
        public GameObject Visual => visual;
        public int MinTime => minTime;
    }
}
