using UnityEngine;
using Game.Services;
using Game.Services.Pooling;

namespace Game.Characters
{
    public class Poser : MonoBehaviour
    {
        [SerializeField] AnimationClip enterAnimation;
        [SerializeField] GameObject fxPrefab;
        GameObject fx;
        Animator animator;
        [SerializeField] PoolerSO pooler;
        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void OnDisable()
        {
            SetPosing(false);
        }

        public void SetPosing(bool isPosing)
        {
            if (isPosing)
            {
                animator.Play(enterAnimation.name);

                if (fxPrefab != null) fx = pooler.Spawn(fxPrefab, transform.position, Quaternion.identity);
            }
            else
            {
                if (fx != null)
                {
                    pooler.Despawn(fx);
                }
            }
        }
    }
}
