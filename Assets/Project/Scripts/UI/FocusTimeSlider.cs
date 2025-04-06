using UnityEngine;
using UnityEngine.UI;
using Game.Events;

namespace Game
{
    public class FocusTimeSlider : MonoBehaviour
    {
        [SerializeField] int startTime = 15;
        Slider slider;

        [SerializeField] IntEventSO OnSetTimer;

        private void Awake()
        {
            slider = GetComponent<Slider>();
            slider.value = startTime / 5;
        }

        private void OnEnable()
        {
            SetFocusTime((int)slider.value);
        }

        private void Start()
        {
            OnSetTimer?.Invoke(startTime);
        }

        public void SetFocusTime(float sliderValue)
        {
            int minutes = (int)sliderValue * 5;
            OnSetTimer?.Invoke(minutes);
        }
    }
}
