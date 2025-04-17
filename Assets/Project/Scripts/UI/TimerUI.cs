using TMPro;
using UnityEngine;

namespace Game.UI
{
    public class TimerUI : MonoBehaviour
    {
        bool debug;
        [SerializeField] TextMeshProUGUI[] texts;

        public void SetTime(string time)
        {
            char[] digits = time.ToCharArray();
            for (int i = 0; i < digits.Length; i++)
            {
                if (debug) Debug.Log(digits[i]);
                texts[i].SetText(digits[i].ToString());
            }
        }
    }
}
