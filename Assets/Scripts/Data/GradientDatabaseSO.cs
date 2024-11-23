using System.Collections.Generic;
using UnityEngine;

namespace Game.Lighting
{
    [CreateAssetMenu(menuName = "Data/Database/Gradients")]
    public class GradientDataseSO : ScriptableObject
    {
        [SerializeField] TwoColorGradient[] gradients;

        public TwoColorGradient GetGradient(string name)
        {
            foreach (TwoColorGradient gradient in gradients)
                if (gradient.name.Equals(name)) return gradient;
            Debug.LogError("No gradient found with name: " + name);
            return null;
        }
    }

    #region Classes
    [System.Serializable]
    public class TwoColorGradient
    {
        public string name;
        public Color topColor;
        public Color bottomColor;
    }
    #endregion
}
