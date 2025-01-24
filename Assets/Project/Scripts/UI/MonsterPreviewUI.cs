using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Data;

namespace Game.UI
{
    public class MonsterPreviewUI : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] TextMeshProUGUI nameField;
        [SerializeField] Image icon;
        [SerializeField] Image background;
        [SerializeField] MonsterStageUI stageUI;
        MonsterPresetSO monster;
        [SerializeField] StringEventSO OnMonsterSelected;
        public void SetPreview(MonsterPresetSO monster)
        {
            this.monster = monster;

            nameField.text = monster.Name;
            icon.sprite = monster.Icon;
            background.color = monster.Rarity.Color;
            stageUI.SetStage(1);
        }

        public void OnSelect()
        {
            if (debug) Debug.Log("Monster " + monster.UDID + " selected");
            OnMonsterSelected?.Invoke(monster.UDID);
        }
    }
}
