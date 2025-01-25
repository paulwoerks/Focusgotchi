using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Rarities/Database")]
    public class RaritiesDB : ScriptableObject
    {
        [SerializeField] public RaritySO[] rarities;

        private void OnValidate()
        {
            for (int i = 0; i < rarities.Length; i++)
            {
                rarities[i].SetIndex(i);
            }
        }

        public bool IsHighestRarity(RaritySO rarity)
        {
            return rarities[rarities.Length - 2] == rarity;
        }

        public RaritySO GetHigherRarity(RaritySO rarity)
        {
            for (int i = 0; i < rarities.Length - 1; i++)
            {
                if (rarity == rarities[i])
                {
                    return rarities[i + 1];
                }
            }
            Debug.LogError(rarity.Name + " is already highest rarity.");
            return null;
        }

        public RaritySO GetRarity(int index) => rarities[index];
    }
}
