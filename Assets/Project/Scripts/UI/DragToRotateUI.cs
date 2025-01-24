using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI
{
    public class DragToRotateUI : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        [Header("Rotation Settings")]
        [SerializeField] private float rotationRate = 5.0f;
        [SerializeField] private bool allowXRotation = true;
        [SerializeField] private bool allowYRotation = true;
        [SerializeField] private bool invertX = false;
        [SerializeField] private bool invertY = false;
        private Vector2 previousInputPosition;
        [Header("References")]
        [SerializeField] Transform target;

        public void OnPointerDown(PointerEventData eventData)
        {
            // Capture the initial pointer position
            previousInputPosition = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            // Calculate delta input from the drag
            Vector2 deltaInput = eventData.position - previousInputPosition;

            float deltaX = allowYRotation ? deltaInput.x * rotationRate * Time.deltaTime : 0;
            float deltaY = allowXRotation ? deltaInput.y * rotationRate * Time.deltaTime : 0;

            if (invertX) deltaX *= -1;
            if (invertY) deltaY *= -1;

            // Apply rotation based on the delta values
            target.Rotate(Vector3.up, -deltaX, Space.World); // Y-axis rotation
            target.Rotate(Vector3.right, deltaY, Space.World); // X-axis rotation

            // Update the previous input position for the next frame
            previousInputPosition = eventData.position;
        }
    }
}