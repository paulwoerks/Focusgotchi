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
        [SerializeField] TextMeshProUGUI countText;
        [SerializeField] Image icon;
        [SerializeField] Image background;
        [SerializeField] MonsterStageUI stageUI;
        MonsterPresetSO monster;
        [SerializeField] StringEventSO OnMonsterSelected;
        public void SetPreview(Monster monster)
        {
            this.monster = monster.Info;

            nameField.text = monster.Info.Name;
            icon.sprite = monster.Info.Icon;
            countText.SetText(monster.Count.ToString());
            background.color = monster.Info.Rarity.Color;
            stageUI.SetStage(monster.Info.Stage);
        }

        public void OnSelect()
        {
            if (debug) Debug.Log("Monster " + monster.Name + " selected");
            OnMonsterSelected?.Invoke(monster.Name);
        }
    }
}
