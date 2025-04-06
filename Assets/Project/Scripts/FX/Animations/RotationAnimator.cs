using UnityEngine;
using DG.Tweening;
using Game.Events;

namespace Game
{
    public class RotationAnimator : MonoBehaviour
    {
        int lastValue = 0;
        [SerializeField] float addAngle = 15f;
        [SerializeField] float addSize = 0.05f;
        [SerializeField] float duration = 0.2f;
        Vector3 desiredRotation = Vector3.zero;
        float desiredSize = 1;

        [Header("Listening to ...")]
        [SerializeField] IntEventSO OnRotate;

        void Awake()
        {
            desiredRotation = transform.rotation.eulerAngles;
        }

        void OnEnable()
        {
            OnRotate.Subscribe(AddRotation, this);
        }

        void OnDisable()
        {
            OnRotate.Unsubscribe(AddRotation, this);
        }

        public void AddRotation(int value)
        {
            if (value > lastValue)
            {
                int times = (value - lastValue) / 5;
                desiredRotation.y += addAngle * times;
                desiredSize += addSize * times;
            }
            if (value < lastValue)
            {
                int times = (lastValue - value) / 5;
                desiredRotation.y -= addAngle * times;
                desiredSize -= addSize * times;
            }
            lastValue = value;

            Sequence sequence = DOTween.Sequence();
            sequence.Append(transform.DORotate(desiredRotation, duration, RotateMode.Fast))
            .Join(transform.DOScale(desiredSize, duration / 2));
        }
    }
}
