using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;

namespace Game
{
    public class ScaleAnimator : MonoBehaviour
    {
        [SerializeField] Vector3 startScale = Vector3.one * 0.8f;
        [SerializeField] Vector3 finalScale = Vector3.one;
        [SerializeField] Ease ease = Ease.OutBounce;
        public UnityEvent OnPoppedIn;
        public UnityEvent OnPoppedOut;
        Sequence sequence;
        public void PopIn(float duration = 0.5f)
        {
            transform.DOKill();
            sequence = DOTween.Sequence();
            sequence.AppendCallback(() => transform.localScale = startScale);
            sequence.Append(transform.DOScale(finalScale, duration).SetEase(ease))
                .OnComplete(OnPoppedIn.Invoke);
        }

        public void PopOut(float duration = 0.5f)
        {
            transform.DOKill();
            sequence = DOTween.Sequence();
            sequence.Append(transform.DOScale(startScale, duration))
                    .OnComplete(OnPoppedOut.Invoke);
        }
    }
}
