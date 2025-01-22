using UnityEngine;
using TMPro;

namespace Game.UI
{
    public class TimeSliderSectionUI : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] int textSizeBig;
        [SerializeField] int textSizeSmall;
        [Header("Components")]
        [SerializeField] TextMeshProUGUI text;

        public void SetValue(int minutes)
        {
            text.fontSize = minutes % 10 == 0 ? textSizeBig : textSizeSmall;
            text.SetText(minutes.ToString());
        }
    }
}
