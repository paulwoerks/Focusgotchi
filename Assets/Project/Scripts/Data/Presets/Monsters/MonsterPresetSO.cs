using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "Monster_Family_00_MonsterName", menuName = "Data/Monsters/Preset")]
    public class MonsterPresetSO : ScriptableObject
    {
        [SerializeField] private string monsterName;
        [SerializeField] private RaritySO rarity;
        [SerializeField] private GameObject visual;
        [SerializeField] private Sprite icon;
        [SerializeField] private MonsterFamilySO family;
        [SerializeField] private protected string udid; // unique identifier to store and pass between scripts
        private int stage;
        public string Name => monsterName;
        public RaritySO Rarity => rarity;
        public GameObject Prefab => visual;
        public Sprite Icon => icon;
        public int Stage => stage;
        public MonsterFamilySO Family => family;
        public string UDID => udid;

        public void SetRarity(RaritySO rarity) => this.rarity = rarity;
        public void SetStage(int stage) => this.stage = stage;

        public void SetPedigree(MonsterFamilySO pedigree) => this.family = pedigree;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(udid))
            {
                udid = System.Guid.NewGuid().ToString();
                Debug.Log($"UDID created for {monsterName}: {udid}");
            }
        }
    }
}
