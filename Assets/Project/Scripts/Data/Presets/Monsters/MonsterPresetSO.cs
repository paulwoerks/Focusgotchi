using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "Monster_Family_00_MonsterName", menuName = "Data/Monsters/Preset")]
    public class MonsterPresetSO : ScriptableObject
    {
        [Header("Info")]
        [SerializeField] private string monsterName;
        [SerializeField] private RaritySO rarity;
        [SerializeField] private MonsterFamilySO family;

        [Header("Visuals")]
        [SerializeField] private GameObject visual;
        [SerializeField] private Sprite icon;
        [SerializeField] private Sprite backgroundSprite;

        private int stage;
        public string Name => monsterName;
        public RaritySO Rarity => rarity;
        public int Stage => stage;
        public MonsterFamilySO Family => family;
        public GameObject Prefab => visual;
        public Sprite Icon => icon;
        public Sprite BackgroundSprite => backgroundSprite;

        public void SetRarity(RaritySO rarity) => this.rarity = rarity;
        public void SetStage(int stage) => this.stage = stage;

        public void SetPedigree(MonsterFamilySO pedigree) => this.family = pedigree;
    }
}
