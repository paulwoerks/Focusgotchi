using Game.Data;
using Game.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class MonsterEvolutionSocketUI : MonoBehaviour, IMonsterSettable, ISelectable
    {
        [SerializeField] SelectionState state;
        [SerializeField] MonsterStageUI stageUI;
        [SerializeField] Image monsterIcon;
        [SerializeField] TextMeshProUGUI countText;
        [SerializeField] GameObject unselectedVisuals;
        [SerializeField] Image[] backgroundImages;
        public void SetUI(Monster monster)
        {
            stageUI.SetStage(monster.Info.Stage);
            countText.SetText($"{monster.Count}/10");
            monsterIcon.sprite = monster.Info.Icon;
            backgroundImages[0].color = monster.Rarity.Gradient.Top;
            backgroundImages[1].color = monster.Rarity.Gradient.Bottom;
        }

        public void SetState(SelectionState state)
        {
            this.state = state;
            switch (state)
            {
                case SelectionState.Unselected:
                    unselectedVisuals.SetActive(true);
                    break;
                default:
                    unselectedVisuals.SetActive(false);
                    break;
            }
        }
    }
}
