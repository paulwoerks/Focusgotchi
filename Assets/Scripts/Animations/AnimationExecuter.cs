using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting.YamlDotNet.Core.Events;

namespace Game
{
    public class AnimationExecuter : MonoBehaviour
    {
        [SerializeField] float duration = 2f;
        Sequence sequence;

        void OnDisable()
        {
            // Stoppt die Animation, wenn das GameObject deaktiviert wird
            sequence?.Kill();
        }

        void Start()
        {
            Breath();
        }

        void Breath()
        {
            sequence = DOTween.Sequence();
            sequence.Append(transform.DOScale(Vector3.one * 1.1f, duration / 2f))
                    .Append(transform.DOScale(Vector3.one * 1f, duration / 2f))
                    .SetLoops(-1, LoopType.Restart);
        }
    }
}
