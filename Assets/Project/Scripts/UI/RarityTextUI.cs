using Game.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Game.UI
{
    public class RarityTextUI : MonoBehaviour
    {
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] TextMeshProUGUI text;
        [SerializeField] LocalizeStringEvent localizationEvent;

        [SerializeField] bool changeColor;
        public void SetRarity(string rarity)
        {
            localizationEvent.StringReference.TableReference = "Rarities";
            localizationEvent.StringReference.TableEntryReference = rarity;
            localizationEvent.RefreshString();

            if (changeColor)
            {
                GradientPresetSO gradient = presetsDB.Gradients.GetGradient(rarity);
                text.colorGradient = new VertexGradient(gradient.Top, gradient.Top, gradient.Bottom, gradient.Bottom);
            }
        }
    }
}
