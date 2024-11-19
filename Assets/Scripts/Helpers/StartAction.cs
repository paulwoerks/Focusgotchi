using UnityEngine;
using UnityEngine.Events;

namespace Game
{
    public class StartAction : MonoBehaviour
    {
        enum Execution { Awake, OnEnable, OnDisable, Start }
        [SerializeField] Execution executionTime = Execution.Start;
        [SerializeField] UnityEvent OnStart;

        void Awake()
        {
            if (executionTime.Equals(Execution.Awake)) OnStart.Invoke();
        }

        void OnEnable()
        {
            if (executionTime.Equals(Execution.OnEnable)) OnStart.Invoke();
        }

        void OnDisable()
        {
            if (executionTime.Equals(Execution.OnDisable)) OnStart.Invoke();
        }

        void Start()
        {
            if (executionTime.Equals(Execution.Start)) OnStart.Invoke();
        }
    }
}
