using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Gradients/Preset")]
    public class GradientPresetSO : ScriptableObject
    {
        [SerializeField] private string gradientName;
        [SerializeField] private Color topColor;
        [SerializeField] private Color bottomColor;
        public string Name => gradientName;
        public Color Top => topColor;
        public Color Bottom => bottomColor;
    }
}
