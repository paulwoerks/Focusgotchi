using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Data/Monsters/Family")]
    public class MonsterFamilySO : ScriptableObject
    {
        [SerializeField] string familyName;
        [SerializeField] RaritySO rarity;
        [SerializeField] MonsterPresetSO[] monsters;
        public MonsterPresetSO[] Monsters => monsters;
        public string Name => familyName;

        private void OnValidate()
        {
            for (int i = 0; i < monsters.Length; i++)
            {
                monsters[i].SetPedigree(this);
                monsters[i].SetStage(i);
                monsters[i].SetRarity(rarity);
            }
        }
    }
}
