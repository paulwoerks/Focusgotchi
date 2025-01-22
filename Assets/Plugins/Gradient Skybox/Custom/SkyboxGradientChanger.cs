using UnityEngine;

namespace Game.Plugins.GradientSkybox
{
    public class SkyboxGradientController : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Settings")]
        [SerializeField] GradientDataseSO gradientDatabase;
        [SerializeField] float transitionTime = 7f;

        [Header("References")]
        [SerializeField] Material material;
        [SerializeField] string topProperty = "_TopColor", bottomProperty = "_BottomColor";

        [Header("Listening to ...")]
        [SerializeField] StringEventSO[] OnEvents;
        TwoColorGradient activeGradient;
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
            activeGradient = gradientDatabase.GetGradient(gradientName);
            timePassed = 0;
        }

        #region Private
        void LerpGradients()
        {
            Color currentTopColor = material.GetColor(topProperty);
            Color currentBottomColor = material.GetColor(bottomProperty);

            timePassed += Time.deltaTime;
            float progress = timePassed / transitionTime;

            material.SetColor(topProperty, Color.Lerp(currentTopColor, activeGradient.topColor, progress));
            material.SetColor(bottomProperty, Color.Lerp(currentBottomColor, activeGradient.bottomColor, progress));

            bool isTransitioned = currentTopColor.Equals(activeGradient.topColor) && currentBottomColor.Equals(activeGradient.bottomColor);
            if (isTransitioned) activeGradient = null;
        }

        public void SetGradient(string gradientName)
        {
            if (debug) Debug.Log(gradientName);
            activeGradient = gradientDatabase.GetGradient(gradientName);
            material.SetColor(topProperty, activeGradient.topColor);
            material.SetColor(bottomProperty, activeGradient.bottomColor);
        }
        #endregion
    }
}
