using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Game.Data;
using Game.Events;

namespace Game.Levels.Focus
{
    public class EggUpgradeUI : MonoBehaviour
    {
        [SerializeField] SessionSO session;
        [SerializeField] TextMeshProUGUI rarityText;
        [SerializeField] TextMeshProUGUI sizeText;
        [SerializeField] TextMeshProUGUI upgradeText;
        [SerializeField] Image upgradeIcon;

        [Header("Listening to ...")]
        [SerializeField] VoidEventSO OnEggUpgrade;

        void OnEnable()
        {
            OnEggUpgrade.Subscribe(UpdateUI, this);
            rarityText.SetText("");
            UpdateUI();
        }

        void OnDisable()
        {
            OnEggUpgrade.Unsubscribe(UpdateUI, this);
        }

        void UpdateUI()
        {
            SetRarity(session.Egg.Rarity);
            SetSize(session.Egg.Size);
        }

        void SetSize(int monsterStage)
        {
            switch (monsterStage)
            {
                case 0:
                    sizeText.SetText("");
                    break;
                case 1:
                    sizeText.SetText("Huge");
                    break;
                case 2:
                    sizeText.SetText("Super Huge");
                    break;
            }
        }

        void SetRarity(RaritySO rarity)
        {
            string oldText = rarityText.text;
            if (oldText == rarity.Name) return;

            rarityText.SetText(rarity.Name);
            rarityText.colorGradient = new VertexGradient(rarity.Gradient.Top, rarity.Gradient.Top, rarity.Gradient.Bottom, rarity.Gradient.Bottom);
        }
    }
}
