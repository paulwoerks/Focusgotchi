using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class EvolveButtonUI : MonoBehaviour, IMonsterSettable
    {
        [SerializeField] float speed = 2f;
        [SerializeField] Slider slider;
        [SerializeField] TextMeshProUGUI amountText;
        [SerializeField] GameObject lockedText;
        [SerializeField] GameObject evolveText;
        [SerializeField] Button button;

        [SerializeField] Image[] rarityColors;
        float finalValue;
        float currentValue;
        Monster monster;

        void OnEnable()
        {
            currentValue = 1f;
            slider.value = 1f;
        }

        public void SetMonster(Monster monster)
        {
            this.monster = monster;
            UpdateUI();
        }

        public void UpdateUI()
        {
            finalValue = 1f - monster.Count / 9f;
            SetButtonText();
            button.interactable = monster.CanEvolve;
            currentValue = 1f;
            slider.value = 1f;

            rarityColors[0].color = monster.Rarity.Gradient.Top;
            rarityColors[1].color = monster.Rarity.Gradient.Bottom;
        }

        void Update()
        {
            if (currentValue > finalValue)
            {
                currentValue -= (1f - finalValue) * speed * Time.deltaTime;
                slider.value = currentValue;
            }
        }

        void SetButtonText()
        {
            amountText.gameObject.SetActive(monster.IsUnlocked && !monster.CanEvolve);
            lockedText.gameObject.SetActive(!monster.IsUnlocked);
            evolveText.SetActive(monster.CanEvolve);

            if (!monster.CanEvolve)
            {
                amountText.SetText($"{monster.Count}/9");
            }
            else
            {
                amountText.SetText("Evolve");
            }
        }
    }
}
