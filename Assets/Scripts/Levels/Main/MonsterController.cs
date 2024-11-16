using System.Collections;
using UnityEngine;

namespace Game
{
    public enum MonsterMode { Preview, Walking }
    public class MonsterController : MonoBehaviour
    {
        [SerializeField] MonsterMode currentMode;
        [Header("Walking")]
        string moveBool = "IsMoving";
        [SerializeField] float moveSpeed = 5f;
        [SerializeField] float rotationSpeed = 30f;
        [SerializeField] Vector2 walkingRange = new Vector2(30f, 10f);
        [SerializeField] Vector2 minMaxIdleTime = new Vector2(2f, 5f);
        [SerializeField] bool hasDestination = false;
        Vector3 destination;
        Coroutine idleRoutine;
        Animator animator;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public void SetMode(MonsterMode mode)
        {
            currentMode = mode;
            if (mode.Equals(MonsterMode.Walking))
            {
                SetIdle();
            }
        }

        void OnDisable()
        {
            StopAllCoroutines();
            idleRoutine = null;
        }

        void Update()
        {
            if (currentMode.Equals(MonsterMode.Walking))
            {
                if (hasDestination) WalkTowardsDestination();
            }
        }

        void WalkTowardsDestination()
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
            Rotate();
            if (Vector3.Distance(transform.position, destination) < 1f)
                SetIdle();
        }

        void Rotate()
        {
            Vector3 targetDirection = (destination - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        void SetIdle()
        {
            if (idleRoutine != null) return;
            hasDestination = false;
            animator.SetBool(moveBool, false);
            idleRoutine = StartCoroutine(IdleTimer());
        }

        void GenerateDestination()
        {
            destination = new Vector3(Random.Range(-walkingRange.x, walkingRange.x), 0, Random.Range(-walkingRange.y, walkingRange.y));
            hasDestination = true;
            animator.SetBool(moveBool, true);
        }


        IEnumerator IdleTimer()
        {
            float idleTime = Random.Range(minMaxIdleTime.x, minMaxIdleTime.y);
            yield return new WaitForSeconds(idleTime);
            GenerateDestination();
            idleRoutine = null;
        }
    }
}
