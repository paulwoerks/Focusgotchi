
using UnityEngine;
using TMPro;

namespace Game.Levels.Timer
{
    public class StartTimeDisplayerUI : MonoBehaviour
    {
        [SerializeField] TextMeshPro[] numberText;

        public void SetTime(int time)
        {
            if (time < 9)
            {
                numberText[0].SetText("0");
                numberText[1].SetText(time.ToString());
            }
            else
            {
                int single = time % 10;
                int tenner = (time - single) / 10;
                numberText[0].SetText(tenner.ToString());
                numberText[1].SetText(single.ToString());
            }
        }
    }
}
