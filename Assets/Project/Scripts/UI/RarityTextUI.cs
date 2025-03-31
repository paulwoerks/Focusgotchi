using Game.Data;
using Game.Management;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    public class RarityTextUI : MonoBehaviour
    {
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] TextMeshProUGUI text;
        public void SetRarity(string rarity)
        {
            text.SetText(rarity);

            GradientPresetSO gradient = presetsDB.Gradients.GetGradient(rarity);
            text.colorGradient = new VertexGradient(gradient.Top, gradient.Top, gradient.Bottom, gradient.Bottom);
        }
    }
}
