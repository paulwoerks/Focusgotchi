using Sirenix.OdinInspector;
using UnityEngine;

namespace Game
{
    public class TimeScaler : MonoBehaviour
    {
        [SerializeField, Range(0f, 2f)] private float timeScale = 1f; // Adjusted range to allow reverse time
        private float lastTimeScale = 1f;

        void Update()
        {
            // Update the global time scale, clamping it between -1f and 2f to avoid invalid values
            Time.timeScale = Mathf.Clamp(timeScale, 0f, 2f);
        }

        [Button("Pause")]
        private void Pause()
        {
            if (Mathf.Approximately(timeScale, 0f))
            {
                // Resume to the last saved time scale
                timeScale = lastTimeScale;
            }
            else
            {
                // Save the current time scale and pause
                lastTimeScale = timeScale;
                timeScale = 0f;
            }
        }
    }
}