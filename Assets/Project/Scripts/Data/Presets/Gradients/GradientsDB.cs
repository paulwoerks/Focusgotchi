using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Gradients/Database")]
    public class GradientsDB : ScriptableObject, IInitializable
    {
        [SerializeField] GradientPresetSO[] gradients;
        Dictionary<string, GradientPresetSO> gradientsDictionary = new();

        void OnValidate()
        {
            Initialize();
        }

        public void Initialize()
        {
            gradientsDictionary.Clear();
            foreach (GradientPresetSO gradient in gradients)
            {
                gradientsDictionary.Add(gradient.Name, gradient);
            }
        }

        public GradientPresetSO GetGradient(string name) => gradientsDictionary[name];
    }
}
