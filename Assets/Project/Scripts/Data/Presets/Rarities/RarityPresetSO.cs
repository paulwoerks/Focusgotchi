using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Data/Rarities/Rarity Preset")]
    public class RarityPresetSO : ScriptableObject
    {
        [SerializeField] private Gradient gradient;

        public string Rarity => name;
        public Gradient Gradient => gradient;


    }
}
