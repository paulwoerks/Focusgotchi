using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

namespace Game
{
    public class MonsterAnimationPlayer : MonoBehaviour
    {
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

        void Start()
        {
            foreach (Transform child in transform)
            {
                if (!child.gameObject.activeSelf) continue;

                if (activeMonster != null)
                {
                    child.gameObject.SetActive(false);
                    continue;
                }
                activeMonster = child.gameObject;
            }

            if (activeMonster == null && transform.childCount > 0)
            {
                activeMonster = transform.GetChild(0).gameObject;
                activeMonster.SetActive(true);
            }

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

        [Button("Set Next Monster")]
        void SetNextMonster()
        {
            List<GameObject> children = new();
            foreach (Transform child in transform) children.Add(child.gameObject);

            if (activeMonster == null && children.Count > 0)
            {
                activeMonster = children[0];
                activeMonster.SetActive(true);
                GetMonsterAnimations();
                return;
            }

            bool setNextChildActive = false;
            for (int i = 0; i < children.Count; i++)
            {
                if (children[i] == activeMonster)
                {
                    activeMonster.SetActive(false);
                    setNextChildActive = true;
                    continue;
                }

                if (setNextChildActive)
                {
                    activeMonster = children[i];
                    activeMonster.SetActive(true);
                    GetMonsterAnimations();
                    return;
                }
            }

            // Loop back to the first child if we reach the end
            if (setNextChildActive && children.Count > 0)
            {
                activeMonster = children[0];
                activeMonster.SetActive(true);
                GetMonsterAnimations();
            }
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