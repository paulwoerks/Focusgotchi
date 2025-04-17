using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class MonsterStageIndicatorUI : MonoBehaviour, ISelectable, IMonsterSettable
    {
        [SerializeField] Image frame;
        [SerializeField] TextMeshProUGUI stageText;
        [SerializeField] Sprite selected;
        [SerializeField] Sprite unselected;
        [SerializeField] GameObject lockIcon;
        public void Select(bool setSelected)
        {
            frame.sprite = setSelected ? selected : unselected;
        }

        public void SetMonster(Monster monster)
        {
            stageText.SetText((monster.Stage + 1).ToString());
            lockIcon.SetActive(!monster.IsUnlocked);
            stageText.gameObject.SetActive(monster.IsUnlocked);
        }
    }
}
