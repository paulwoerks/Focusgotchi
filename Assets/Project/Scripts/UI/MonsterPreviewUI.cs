using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Data;

namespace Game
{
    public class MonsterPreviewUI : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] TextMeshProUGUI nameField;
        [SerializeField] Image icon;
        MonsterPresetSO monster;
        [SerializeField] StringEventSO OnMonsterSelected;
        public void SetPreview(MonsterPresetSO monster)
        {
            this.monster = monster;

            nameField.text = monster.Name;
            icon.sprite = monster.Icon;
        }

        public void OnClick()
        {
            if (debug) Debug.Log("Monster " + monster.UDID + " selected");
            OnMonsterSelected?.Invoke(monster.UDID);
        }
    }
}
