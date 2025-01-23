using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "MonsterPreset", menuName = "Data/Presets/Monster Preset")]
    public class MonsterPresetSO : ScriptableObject
    {
        [SerializeField] string monsterName;
        [SerializeField] RarityPresetSO rarity;
        [SerializeField] GameObject visual;
        [SerializeField] Sprite icon;
        public string Name => monsterName;
        public RarityPresetSO Rarity => rarity;
        public GameObject Visual => visual;
        public Sprite Icon => icon;

        [SerializeField]
        private protected string uniqueID;

        public string UDID => uniqueID;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(uniqueID))
            {
                uniqueID = System.Guid.NewGuid().ToString();
            }
        }
    }
}
