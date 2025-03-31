using TMPro;
using UnityEngine;

namespace Game.UI
{
    public class NotificationIndicatorUI : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI textMesh;
        void OnEnable()
        {
            SetActive(false);
        }

        public void SetCount(int count)
        {
            SetActive(count > 0);
            SetText(count.ToString());
        }

        public void SetActive(bool active)
        {
            transform.GetChild(0).gameObject.SetActive(active);
        }

        public void SetText(string text)
        {
            textMesh?.SetText(text);
        }
    }
}
