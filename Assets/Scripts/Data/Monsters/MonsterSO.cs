using UnityEngine;

namespace Game
{
    [CreateAssetMenu(fileName = "Monster", menuName = "Data/Monsters/Monster")]
    public class MonsterSO : ScriptableObject
    {
        [SerializeField] string monsterName;
        [SerializeField] Rarity rarity;
        [TextArea] public string description;
        [SerializeField] GameObject visual;
        [SerializeField] Sprite icon;
        public string Name => monsterName;
        public Rarity Rarity => rarity;
        public GameObject Visual => visual;
        public Sprite Icon => icon;
        [SerializeField] EvolutionTreeSO tree;
        public string Description => description;
        public EvolutionTreeSO Tree => tree;

        public void SetTree(EvolutionTreeSO tree)
        {
            this.tree = tree;
        }

        public void SetRarity(Rarity rarity)
        {
            this.rarity = rarity;
        }
    }
}
