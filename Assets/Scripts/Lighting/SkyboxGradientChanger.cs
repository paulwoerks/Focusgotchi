using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class SkyboxGradientController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] TwoColorGradient[] gradients;
        [SerializeField] float transitionTime = 7f;
        [Tooltip("Optional")]
        [SerializeField] string startGradient;

        [Header("References")]
        [SerializeField] Material material;
        [SerializeField] string topProperty = "_TopColor", bottomProperty = "_BottomColor";

        [Header("Listening to ...")]
        [SerializeField] StringEventSO[] OnEvents;

        Dictionary<string, TwoColorGradient> gradientsDictionary = new();
        TwoColorGradient activeGradient;
        float timePassed;

        #region Life Cycle
        private void Awake()
        {
            foreach (TwoColorGradient gradient in gradients)
            {
                gradientsDictionary.Add(gradient.name, gradient);
            }

            if (!startGradient.Equals("")) SetGradient(startGradient);
        }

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

        public void StartTransition(string name)
        {
            activeGradient = gradientsDictionary[name];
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

        void SetGradient(string gradientName)
        {
            activeGradient = gradientsDictionary[gradientName];
            material.SetColor(topProperty, activeGradient.topColor);
            material.SetColor(bottomProperty, activeGradient.bottomColor);
        }
        #endregion

        #region Classes
        [System.Serializable]
        public class TwoColorGradient
        {
            public string name;
            public Color topColor;
            public Color bottomColor;
        }
        #endregion
    }
}
