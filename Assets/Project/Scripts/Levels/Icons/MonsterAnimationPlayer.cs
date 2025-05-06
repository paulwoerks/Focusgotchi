using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Game.Data;
using Game.Services.Pooling;

namespace Game.Levels.Icons
{
    public class MonsterAnimationPlayer : MonoBehaviour
    {
        [SerializeField] PoolerSO pooler;
        [SerializeField] MonstersDB monstersDB;
        private AnimationClip[] animations; // Fetched animations (read-only in Inspector)

        [ShowInInspector, ValueDropdown("AvailableAnimations", IsUniqueList = true)]
        private AnimationClip AnimationToPlay
        {
            get => animationToPlay;
            set
            {
                animationToPlay = value;
                PlayAnimation(); // Automatically play the animation when it's selected
            }
        }

        private AnimationClip animationToPlay; // Backing field for the dropdown
        private GameObject activeMonster;
        private Animator activeAnimator;

        int activeIndex = 0;

        void Awake()
        {
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(false);
            }
            SetMonsterActive(0);
        }

        void SetMonsterActive(int index)
        {
            if (activeMonster != null)
            {
                pooler.Despawn(activeMonster);
            }
            activeMonster = pooler.Spawn(monstersDB.GetAllMonsters()[index].Prefab, transform.position, transform.rotation, transform);
            GetMonsterAnimations();
        }

        void PlayAnimation()
        {
            if (animationToPlay == null || activeAnimator == null)
            {
                Debug.LogWarning("No animation selected or Animator is missing.");
                return;
            }

            activeAnimator.Play(animationToPlay.name);
            Debug.Log($"Playing animation: {animationToPlay.name}");
        }

        [Button("Prev")]
        void SetPreviousMonster()
        {
            int index = activeIndex - 1;
            int monstersTotal = monstersDB.GetAllMonsters().Count;
            if (index < 0)
            {
                index += monstersTotal;
            }
            index %= monstersTotal;
            SetMonsterActive(index);
        }

        [Button("Next")]
        void SetNextMonster()
        {
            int index = activeIndex + 1;
            int monstersTotal = monstersDB.GetAllMonsters().Count;
            if (index < 0)
            {
                index += monstersTotal;
            }
            index %= monstersTotal;
            SetMonsterActive(index);
        }

        void GetMonsterAnimations()
        {
            if (activeMonster == null) return;

            activeAnimator = activeMonster.GetComponent<Animator>();
            if (activeAnimator == null)
            {
                Debug.LogWarning($"No Animator found on {activeMonster.name}");
                animations = null;
                animationToPlay = null;
                return;
            }

            // Retrieve animation clips from the Animator's runtime controller
            AnimatorOverrideController overrideController = activeAnimator.runtimeAnimatorController as AnimatorOverrideController;
            RuntimeAnimatorController controller = overrideController != null ? overrideController.runtimeAnimatorController : activeAnimator.runtimeAnimatorController;

            animations = controller.animationClips;

            // Reset selected animation and populate dropdown
            animationToPlay = animations.Length > 0 ? animations[0] : null;
        }

        // Dropdown source for animations
        private IEnumerable<AnimationClip> AvailableAnimations()
        {
            return animations;
        }
    }
}