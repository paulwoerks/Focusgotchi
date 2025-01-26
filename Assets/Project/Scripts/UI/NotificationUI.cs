using TMPro;
using UnityEngine;

namespace Game.UI
{
    public class NotificationUI : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI textMesh;
        void OnEnable()
        {
            SetActive(false);
        }

        public void SetActive(bool active, string text = "")
        {
            transform.GetChild(0).gameObject.SetActive(active);
            textMesh?.SetText(text);
        }
    }
}
