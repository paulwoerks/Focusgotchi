using Game.Data;
using Game.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class MonsterCardUI : MonoBehaviour, IMonsterSettable
    {
        [SerializeField] SelectionState selectionState;
        [SerializeField] Image monsterImage;
        [SerializeField] Image monsterBackground;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI rarityText;
        [SerializeField] TextMeshProUGUI countText;
        [SerializeField] RectTransform countFrame;
        [SerializeField] MonsterStageUI stageUI;

        [SerializeField] StringEventSO OnSetMonsterOverviewUI;

        Monster monster;

        public void SetMonster(Monster monster)
        {
            this.monster = monster;
            monsterImage.sprite = monster.Info.Icon;
            monsterBackground.sprite = monster.Info.BackgroundSprite;
            nameText.SetText(monster.Name);
            rarityText.SetText(monster.Rarity.Name);
            countText.SetText(monster.Count.ToString());
            int countFrameWidth = monster.Count > 9 ? 140 : 120;
            countFrame.sizeDelta = new Vector2(countFrameWidth, countFrame.sizeDelta.y);
            stageUI.SetStage(monster.Info.Stage);
        }

        public void SetMonsterOverviewUI()
        {
            OnSetMonsterOverviewUI?.Invoke(monster.Name);
        }
    }
}
