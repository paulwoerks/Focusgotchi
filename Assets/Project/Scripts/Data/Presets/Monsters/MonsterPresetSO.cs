using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "Monster_Family_00_MonsterName", menuName = "Data/Monsters/Preset")]
    public class MonsterPresetSO : ScriptableObject
    {
        [SerializeField] string monsterName;
        [SerializeField] RaritySO rarity;
        [SerializeField] GameObject visual;
        [SerializeField] Sprite icon;
        [SerializeField] MonsterFamilySO family;
        private int stage;
        public string Name => monsterName;
        public RaritySO Rarity => rarity;
        public GameObject Visual => visual;
        public Sprite Icon => icon;
        public int Stage => stage;
        public MonsterFamilySO Family => family;
        private protected string uniqueID;
        public string UDID => uniqueID;

        public void SetRarity(RaritySO rarity) => this.rarity = rarity;
        public void SetStage(int stage) => this.stage = stage;

        public void SetPedigree(MonsterFamilySO pedigree) => this.family = pedigree;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(uniqueID))
            {
                uniqueID = System.Guid.NewGuid().ToString();
                Debug.Log($"UDID created for {monsterName}: {uniqueID}");
            }
        }
    }
}
