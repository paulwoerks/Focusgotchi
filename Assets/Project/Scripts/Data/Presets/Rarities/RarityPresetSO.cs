using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Data/Rarities/Rarity Preset")]
    public class RarityPresetSO : ScriptableObject
    {
        [SerializeField] Color color;
        [SerializeField] private Gradient gradient;

        public string Name => name;
        public Color Color => color;
        public Gradient Gradient => gradient;
    }
}
