using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Rarities/Preset")]
    public class RaritySO : ScriptableObject
    {
        [SerializeField] private Color color;
        [SerializeField] private Gradient gradient;
        private int index;
        public string Name => name;
        public Color Color => color;
        public Gradient Gradient => gradient;

        public int Index => index;

        public void SetIndex(int index) => this.index = index;
    }
}
