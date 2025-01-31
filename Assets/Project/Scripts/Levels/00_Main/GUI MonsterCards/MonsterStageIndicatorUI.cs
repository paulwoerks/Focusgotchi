using System.Collections;
using System.Collections.Generic;
using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class MonsterStageIndicatorUI : MonoBehaviour, ISelectable, IMonsterSettable
    {
        [SerializeField] Image frame;
        [SerializeField] Image gradient;
        [SerializeField] TextMeshProUGUI stageText;
        [SerializeField] Color unselectedColor;
        public void SetState(SelectionState state)
        {
            switch (state)
            {
                case SelectionState.Selected:
                    stageText.color = Color.white;
                    gradient.gameObject.SetActive(true);
                    break;
                case SelectionState.Unselected:
                    frame.color = unselectedColor;
                    stageText.color = unselectedColor;
                    gradient.gameObject.SetActive(false);
                    break;
            }
        }

        public void SetMonster(Monster monster)
        {
            stageText.SetText((monster.Info.Stage + 1).ToString());
            frame.color = monster.Rarity.Gradient.Top;
            gradient.color = monster.Rarity.Gradient.Bottom;
        }
    }
}
