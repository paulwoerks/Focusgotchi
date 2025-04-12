using UnityEngine;
using UnityEngine.Localization;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Rarities/Preset")]
    public class RaritySO : ScriptableObject
    {
        [SerializeField] private Color color;
        [SerializeField] GradientPresetSO gradient;
        private int index;
        public string Name => name;
        public Color Color => color;
        public GradientPresetSO Gradient => gradient;

        public int Index => index;

        public void SetIndex(int index) => this.index = index;
    }
}
