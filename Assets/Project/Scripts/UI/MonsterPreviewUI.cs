using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    public class MonsterPreviewUI : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI nameField;
        [SerializeField] Image icon;
        MonsterPresetSO monster;
        public void SetPreview(MonsterPresetSO monster)
        {
            this.monster = monster;

            nameField.text = monster.Name;
            icon.sprite = monster.Icon;
        }
    }
}
