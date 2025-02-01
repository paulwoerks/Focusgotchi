using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI
{
    public class DragToRotateUI : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        [SerializeField] bool debug;

        [Header("Rotation Settings")]
        [SerializeField] private float rotationRate = 5.0f;
        [SerializeField] private bool allowXRotation = true;
        [SerializeField] private bool allowYRotation = true;
        [SerializeField] private bool allowZRotation = false;
        [SerializeField] private bool invertX = false;
        [SerializeField] private bool invertY = false;
        [SerializeField] private bool invertZ = false;
        [SerializeField] private bool lockFirstAxis = true;
        [SerializeField] private float deadZoneThreshold = 2.0f; // Dead zone for detecting drag pauses

        [Header("References")]
        [SerializeField] private Transform target;

        private Vector2 previousInputPosition;
        private Axis lockedAxis = Axis.None; // Tracks the current locked axis
        private bool isWithinDeadZone = false;

        private enum Axis { None, Horizontal, Vertical }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Capture the initial pointer position and reset variables
            previousInputPosition = eventData.position;
            lockedAxis = Axis.None;
            isWithinDeadZone = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (debug) Debug.Log("OnDrag");
            // Calculate delta input from the drag
            Vector2 deltaInput = eventData.position - previousInputPosition;

            // Check if movement is within the dead zone
            if (deltaInput.sqrMagnitude < deadZoneThreshold * deadZoneThreshold)
            {
                isWithinDeadZone = true;
                return; // Ignore tiny movements
            }
            else if (isWithinDeadZone)
            {
                // Reset locked axis when movement resumes after being in the dead zone
                lockedAxis = Axis.None;
                isWithinDeadZone = false;
            }

            // Determine the locked axis if needed
            if (lockFirstAxis && lockedAxis == Axis.None)
            {
                if (Mathf.Abs(deltaInput.x) > Mathf.Abs(deltaInput.y) && allowYRotation)
                {
                    lockedAxis = Axis.Horizontal; // Lock horizontal (Y-axis rotation)
                }
                else if (allowXRotation)
                {
                    lockedAxis = Axis.Vertical; // Lock vertical (X-axis rotation)
                }
            }

            // Handle rotation based on the locked axis
            float deltaX = 0, deltaY = 0;

            if (!lockFirstAxis || lockedAxis == Axis.Horizontal)
            {
                deltaX = allowYRotation ? deltaInput.x * rotationRate * Time.unscaledDeltaTime : 0;
                if (invertX) deltaX *= -1;
                target.Rotate(Vector3.up, -deltaX, Space.World); // Y-axis rotation
            }

            if (!lockFirstAxis || lockedAxis == Axis.Vertical)
            {
                deltaY = allowXRotation ? deltaInput.y * rotationRate * Time.unscaledDeltaTime : 0;
                if (invertY) deltaY *= -1;
                target.Rotate(Vector3.right, deltaY, Space.World); // X-axis rotation
            }

            if (allowZRotation)
            {
                // Optionally rotate around the Z-axis based on input
                float deltaZ = (invertZ ? -deltaInput.x : deltaInput.x) * rotationRate * Time.unscaledDeltaTime;
                target.Rotate(Vector3.forward, deltaZ, Space.World); // Z-axis rotation
            }

            // Update the previous input position for the next frame
            previousInputPosition = eventData.position;
        }
    }
}