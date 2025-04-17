using UnityEngine;

namespace Game.Levels.Hatch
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
