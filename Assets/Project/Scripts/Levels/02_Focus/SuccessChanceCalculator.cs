using UnityEngine;

namespace Game.Levels.Focus
{
    [System.Serializable]
    public class SuccessChanceCalculator
    {
        [SerializeField, Range(0f, 100f)] float successRate = 1.0f;
        public bool IsSuccess(float modifier)
            => Random.Range(0f, 100f) <= successRate + modifier;
    }
}