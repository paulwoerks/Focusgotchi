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
        public void Select(bool setSelected)
        {
            stageText.color = setSelected ? Color.white : unselectedColor;
            if (!setSelected)
            {
                gradient.gameObject.SetActive(false);
                frame.color = unselectedColor;
                stageText.color = unselectedColor;
            }
        }

        public void SetMonster(Monster monster)
        {
            stageText.SetText((monster.Stage + 1).ToString());
            frame.color = monster.Rarity.Gradient.Top;
            gradient.gameObject.SetActive(true);
            gradient.color = monster.Rarity.Gradient.Bottom;
        }
    }
}
