using UnityEngine;
using Game.Data;
using Game.Management;

namespace Game.Plugins.GradientSkybox
{
    public class SkyboxGradientController : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Settings")]
        [SerializeField] float transitionTime = 7f;

        [Header("References")]
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] Material material;
        [SerializeField] string topProperty = "_TopColor", bottomProperty = "_BottomColor";

        [Header("Listening to ...")]
        [SerializeField] StringEventSO[] OnEvents;
        GradientPresetSO activeGradient;
        float timePassed;

        #region Life Cycle

        void OnEnable()
        {
            foreach (StringEventSO OnEvent in OnEvents)
            {
                OnEvent.Subscribe(StartTransition, this);
            }
        }

        void OnDisable()
        {
            foreach (StringEventSO OnEvent in OnEvents)
            {
                OnEvent.Unsubscribe(StartTransition, this);
            }
        }

        void Update()
        {
            if (activeGradient != null) LerpGradients();
        }
        #endregion

        public void StartTransition(string gradientName)
        {
            if (debug) Debug.Log(gradientName);
            activeGradient = presetsDB.Gradients.GetGradient(gradientName);
            timePassed = 0;
        }

        #region Private
        void LerpGradients()
        {
            Color currentTopColor = material.GetColor(topProperty);
            Color currentBottomColor = material.GetColor(bottomProperty);

            timePassed += Time.deltaTime;
            float progress = timePassed / transitionTime;

            material.SetColor(topProperty, Color.Lerp(currentTopColor, activeGradient.Top, progress));
            material.SetColor(bottomProperty, Color.Lerp(currentBottomColor, activeGradient.Bottom, progress));

            bool isTransitioned = currentTopColor.Equals(activeGradient.Top) && currentBottomColor.Equals(activeGradient.Bottom);
            if (isTransitioned) activeGradient = null;
        }

        public void SetGradient(string gradientName)
        {
            if (debug) Debug.Log(gradientName);
            activeGradient = presetsDB.Gradients.GetGradient(gradientName);
            material.SetColor(topProperty, activeGradient.Top);
            material.SetColor(bottomProperty, activeGradient.Bottom);
        }
        #endregion
    }
}
