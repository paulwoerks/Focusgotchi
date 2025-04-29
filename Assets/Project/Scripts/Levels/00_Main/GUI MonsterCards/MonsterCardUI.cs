using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Game.Events;
using Game.UI;

namespace Game.Levels.Main
{
    public class MonsterCardUI : MonoBehaviour, IMonsterSettable
    {
        [SerializeField] Image icon;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI countText;
        [SerializeField] Slider slider;
        [SerializeField] Image sliderFill;
        [SerializeField] Image sliderFillGradient;
        [SerializeField] RarityTextUI rarityTextUI;
        [SerializeField] TextMeshProUGUI stageText;
        [SerializeField] Button button;
        [SerializeField] GameObject lockedObj;
        [SerializeField] GameObject unlockedObj;
        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnSetMonsterOverviewUI;

        Monster monster;

        public void SetMonster(Monster monster)
        {
            this.monster = monster;
            icon.sprite = monster.Icon;
            nameText.SetText(monster.Name);
            countText.SetText($"{monster.Count}/9");
            slider.value = Mathf.Clamp((float)(monster.Count / 9f), 0f, 1f);
            stageText.SetText((monster.Stage + 1).ToString());
            rarityTextUI.SetRarity(monster.Rarity.Name);
            sliderFill.color = monster.Rarity.Gradient.Top;
            sliderFillGradient.color = monster.Rarity.Gradient.Bottom;
        }

        public void SetUnlocked(bool isUnlocked)
        {
            button.interactable = isUnlocked;
            lockedObj.SetActive(!isUnlocked);
            unlockedObj.SetActive(isUnlocked);
            icon.color = isUnlocked ? Color.white : new Color(0, 0, 0, 0.9f);
        }

        public void SetMonsterOverviewUI()
        {
            OnSetMonsterOverviewUI?.Invoke(monster.Name);
        }
    }
}
