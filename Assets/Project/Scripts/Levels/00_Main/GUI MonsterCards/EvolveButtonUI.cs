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
        [SerializeField] TextMeshProUGUI buttonText;
        [SerializeField] Button button;
        float finalValue;
        float currentValue;

        bool canEvolve => finalValue <= 0f;
        Monster monster;

        public void SetMonster(Monster monster)
        {
            this.monster = monster;
            finalValue = 1f - monster.Count / 10f;
            SetButtonText();
            button.interactable = canEvolve;
            currentValue = 1f;
            slider.value = 1f;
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
            if (!monster.IsUnlocked)
            {
                buttonText.SetText("Locked");
                return;
            }
            if (!canEvolve)
            {
                buttonText.SetText($"{monster.Count}/10");
            }
            else
            {
                buttonText.SetText("Evolve");
            }
        }
    }
}
