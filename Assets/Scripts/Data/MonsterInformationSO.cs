using UnityEngine;

namespace Game
{
    [CreateAssetMenu(fileName = "new Monster", menuName = "Data/Monsters/Monster")]
    public class MonsterInformationSO : ScriptableObject
    {
        public GameObject Prefab => prefab;
        public Rarity Rarity => rarity;
        public string Description => description;

        [SerializeField] GameObject prefab;
        public Rarity rarity;
        [TextArea] public string description;
    }
}
