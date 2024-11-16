using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Data/Egg")]
    public class EggSO : ScriptableObject
    {
        [SerializeField] EggType type = new();
        [SerializeField] int upgradeSlots;

        public EggType Type => type;
        public int UpgradeSlots => upgradeSlots;

        public void SetType(EggType type)
        {
            this.type = type;
        }

        public void SetUpgradeSlots(int slots)
        {
            upgradeSlots = slots;
        }
    }
}
