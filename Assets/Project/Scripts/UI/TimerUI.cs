using System.Linq;
using Sirenix.Utilities;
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
            switch (digits.Length)
            {
                case 1:
                    texts[0].SetText("0");
                    texts[1].SetText(digits[0].ToString());
                    break;
                default:
                    for (int i = 0; i < digits.Length; i++)
                    {
                        if (debug) Debug.Log(digits[i]);
                        texts[i].SetText(digits[i].ToString());
                    }
                    break;
            }
        }
    }
}
