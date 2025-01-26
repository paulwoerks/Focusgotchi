using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Gradients/Database")]
    public class GradientsDB : ScriptableObject
    {
        [SerializeField] GradientPresetSO[] gradients;
        Dictionary<string, GradientPresetSO> gradientsDictionary = new();

        void OnValidate()
        {
            gradientsDictionary = new();
            foreach (GradientPresetSO gradient in gradients)
            {
                gradientsDictionary.Add(gradient.Name, gradient);
            }
        }

        public GradientPresetSO GetGradient(string name) => gradientsDictionary[name];
    }
}
