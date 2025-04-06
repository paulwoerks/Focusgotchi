using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Events;

namespace Game.Levels.Main
{
    public class MonsterCardUI : MonoBehaviour, IMonsterSettable
    {
        [SerializeField] Image monsterImage;
        [SerializeField] Image[] gradients;
        [SerializeField] Image background;
        [SerializeField] Image levelIcon;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI countText;
        [SerializeField] TextMeshProUGUI stageText;
        [SerializeField] StringEventSO OnSetMonsterOverviewUI;

        Monster monster;

        public void SetMonster(Monster monster)
        {
            this.monster = monster;
            monsterImage.sprite = monster.Icon;
            foreach (Image gradient in gradients)
            {
                gradient.color = monster.Rarity.Gradient.Bottom;
            }
            levelIcon.color = monster.Rarity.Gradient.Top;
            background.color = monster.Rarity.Gradient.Top;
            nameText.SetText(monster.Name);
            countText.SetText(monster.Count.ToString());
            stageText.SetText((monster.Stage + 1).ToString());
        }

        public void SetMonsterOverviewUI()
        {
            OnSetMonsterOverviewUI?.Invoke(monster.Name);
        }
    }
}
