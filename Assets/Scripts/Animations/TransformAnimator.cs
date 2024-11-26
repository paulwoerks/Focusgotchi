using UnityEngine;

namespace Game
{
    public class TransformAnimator : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] bool isActive = true;
        [SerializeField] float rotationSpeed = 90f;
        [SerializeField] Vector3 rotationAngle = Vector3.forward;

        public void SetActive(bool isActive)
        {
            this.isActive = isActive;
            if (debug) Debug.Log(isActive);
        }

        void Update()
        {
            if (isActive) transform.eulerAngles += rotationAngle * rotationSpeed * Time.deltaTime;
        }
    }
}
