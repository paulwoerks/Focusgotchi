using UnityEngine;

namespace Game
{
    [CreateAssetMenu(fileName = "Monster", menuName = "Data/Monsters/Monster")]
    public class MonsterSO : ScriptableObject
    {
        [SerializeField] string monsterName;
        [SerializeField] RarityPresetSO rarity;
        [SerializeField] GameObject visual;
        [SerializeField] Sprite icon;
        public string Name => monsterName;
        public RarityPresetSO Rarity => rarity;
        public GameObject Visual => visual;
        public Sprite Icon => icon;
    }
}
