using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class MonsterCardUI : MonoBehaviour, IMonsterSettable, ISelectable
    {
        [SerializeField] SelectionState selectionState;
        [SerializeField] Image monsterImage;
        [SerializeField] Image monsterBackground;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI rarityText;
        [SerializeField] TextMeshProUGUI countText;
        [SerializeField] GameObject[] stageIcons;

        [SerializeField] GameObject[] selectionStates;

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
            SetStageIcons();
        }

        void SetStageIcons()
        {
            for (int i = 0; i < stageIcons.Length; i++)
            {
                stageIcons[i].SetActive(i <= monster.Info.Stage);
            }
        }

        public void SetState(SelectionState state)
        {
            this.selectionState = state;
            ApplySelectionState();
        }

        void ApplySelectionState()
        {
            switch (selectionState)
            {
                case SelectionState.None:
                    selectionStates[0].SetActive(false);
                    selectionStates[1].SetActive(false);
                    break;
                case SelectionState.Selected:
                    selectionStates[0].SetActive(true);
                    selectionStates[1].SetActive(false);
                    break;
                case SelectionState.Unselected:
                    selectionStates[0].SetActive(false);
                    selectionStates[1].SetActive(false);
                    break;
            }
        }

        public void SetMonsterOverviewUI()
        {
            OnSetMonsterOverviewUI?.Invoke(monster.Name);
        }

        public void SetState_Selected()
        {
            selectionStates[0].SetActive(true);
            selectionStates[1].SetActive(false);
        }

        public void SetState_Unselected()
        {
            selectionStates[0].SetActive(false);
            selectionStates[1].SetActive(false);
        }

        public void SetState_Neutral()
        {
            selectionStates[0].SetActive(false);
            selectionStates[1].SetActive(false);
        }
    }
}
