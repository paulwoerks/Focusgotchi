using UnityEngine;
using Game.Events;

namespace Game
{
    public class IntEventTextUI : BaseEventTextUI
    {
        [Header("Listening to ...")]
        [SerializeField] IntEventSO OnTextChanged;

        private void OnEnable()
        {
            if (UpdateOnEnable) SetText(OnTextChanged.Value);

            OnTextChanged.Subscribe(SetText, gameObject);
        }

        private void OnDisable()
        {
            OnTextChanged.Unsubscribe(SetText, gameObject);
        }

        void SetText(int value)
        {
            string text = ConvertText(value.ToString());
            TextMesh.SetText(text);
        }
    }
}