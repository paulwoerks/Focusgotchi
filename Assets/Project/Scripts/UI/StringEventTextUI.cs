using UnityEngine;
using Game.Events;

namespace Game
{
    public class StringEventTextUI : BaseEventTextUI
    {
        [Header("Listening to ...")]
        [SerializeField] StringEventSO OnTextChanged;

        private void OnEnable()
        {
            if (UpdateOnEnable) SetText(OnTextChanged.Value);

            OnTextChanged.Subscribe(SetText, gameObject);
        }

        private void OnDisable()
        {
            OnTextChanged.Unsubscribe(SetText, gameObject);
        }

        void SetText(string value)
        {
            string text = ConvertText(value);
            TextMesh.SetText(text);
        }
    }
}
