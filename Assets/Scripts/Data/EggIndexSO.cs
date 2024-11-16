using UnityEngine;

namespace Game
{
    [CreateAssetMenu(menuName = "Data/Collections/Egg Index")]
    public class EggIndexSO : ScriptableObject
    {
        public EggType[] types;

        public EggType GetByStartTime(int minutes)
        {
            // 5 Minuten
            for (int i = types.Length - 1; i >= 0; i--)
            {
                if (types[i].minTime <= minutes) return types[i];
            }
            return null;
        }

        public EggType GetType(Rarity rarity)
        {
            return types[(int)rarity];
        }
    }
}
