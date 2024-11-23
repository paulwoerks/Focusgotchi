using System.Collections;
using UnityEngine;

namespace Game
{
    public class Patroller : MonoBehaviour
    {
        string moveBool = "IsMoving";
        bool isPatrolling;
        bool isIdle;
        Coroutine idleRoutine;
        Animator animator;
        [SerializeField] float moveSpeed = 5f;
        [SerializeField] float rotationSpeed = 30f;
        [SerializeField] Vector2 walkingRange = new Vector2(30f, 10f);
        [SerializeField] Vector2 minMaxIdleTime = new Vector2(2f, 5f);
        Vector3 destination;

        #region Life Cyle
        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        void OnDisable()
        {
            StopPatrolling();
        }

        void Update()
        {
            if (!isPatrolling) return;
            if (!isIdle)
            {
                WalkToDestination();
            }
            HandleRotation();
        }
        #endregion

        public void StopPatrolling()
        {
            isPatrolling = false;
            if (idleRoutine != null)
            {
                StopCoroutine(idleRoutine);
                idleRoutine = null;
            }
        }

        public void SetPatrolling()
        {
            isPatrolling = true;
            SetIdle();
        }

        void WalkToDestination()
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
            if (Vector3.Distance(transform.position, destination) < 1f)
                SetIdle();
        }

        void HandleRotation()
        {
            Vector3 targetDirection = (destination - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        void SetIdle()
        {
            if (idleRoutine != null) return;
            isIdle = true;
            animator.SetBool(moveBool, false);
            idleRoutine = StartCoroutine(IdleTimer());

            destination = transform.position + new Vector3(-1f, 0f, Random.Range(0.5f, 3f));
        }

        void SetWalking()
        {
            destination = PickDestination();
            isIdle = false;
            animator.SetBool(moveBool, true);
        }

        Vector3 PickDestination()
        {
            return new Vector3(Random.Range(-walkingRange.x, walkingRange.x), transform.position.y, Random.Range(-walkingRange.y, walkingRange.y));
        }

        IEnumerator IdleTimer()
        {
            float idleTime = Random.Range(minMaxIdleTime.x, minMaxIdleTime.y);
            yield return new WaitForSeconds(idleTime);
            SetWalking();
            idleRoutine = null;
        }
    }
}
