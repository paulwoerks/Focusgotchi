using UnityEngine;

namespace Game.Levels.Focus
{
    public class EggSizeUpgrader : MonoBehaviour
    {
        [SerializeField] private float[] sizes;

        public void UpgradeEggSize(int size)
        {
            transform.localScale = Vector3.one * sizes[size];
        }
    }
}
