using Game.Data;
using Game.Management;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    public class RarityTextUI : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI text;
        public void SetRarity(string rarity)
        {
            text.SetText(rarity);

            GradientPresetSO gradient = Singleton.Database.Gradients.GetGradient(rarity);
            text.colorGradient = new VertexGradient(gradient.Top, gradient.Top, gradient.Bottom, gradient.Bottom);
        }
    }
}
