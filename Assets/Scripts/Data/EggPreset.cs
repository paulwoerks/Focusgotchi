using UnityEngine;

namespace Game
{
    [System.Serializable]
    public class EggPreset
    {
#if UNITY_EDITOR
        [SerializeField] string name;
#endif
        [SerializeField] Rarity rarity;
        [SerializeField] GameObject visual;
        [SerializeField] int minTime;
        public Rarity Rarity => rarity;
        public GameObject Visual => visual;
        public int MinTime => minTime;
    }
}
