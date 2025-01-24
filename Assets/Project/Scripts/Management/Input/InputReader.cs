using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Management.Input
{
    public class InputReader : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] int touchCount;
        private bool isZoom;
        private float previousPinchDistance;

        // Events
        public Action<float> OnZoom;
        public Action<Vector2> OnDrag;

        public Action OnPrimaryUp;

        public bool IsPrimary => touchCount > 0;
        public bool IsZoom => isZoom;
        public int TouchCount => touchCount;
        public Vector2 PrimaryPosition { get; private set; }
        public Vector2 PrimaryDelta { get; private set; }

        public Vector2 SecondaryPosition { get; private set; }
        public Vector2 SecondaryDelta { get; private set; }

        // References
        private GameInput gameInput;

        private void OnEnable()
        {
            gameInput ??= new();
            gameInput.Gameplay.Enable();

            gameInput.Gameplay.PrimaryPress.started += ctx => StartPrimary(ctx);
            gameInput.Gameplay.PrimaryPress.canceled += ctx => EndPrimary(ctx);

            gameInput.Gameplay.SecondaryPress.started += ctx => StartSecondary(ctx);
            gameInput.Gameplay.SecondaryPress.canceled += ctx => EndSecondary(ctx);

            gameInput.Gameplay.Scroll.performed += ctx => HandleScroll(ctx);
        }

        private void OnDisable()
        {
            gameInput.Gameplay.Disable();

            gameInput.Gameplay.PrimaryPress.started -= ctx => StartPrimary(ctx);
            gameInput.Gameplay.PrimaryPress.canceled -= ctx => EndPrimary(ctx);

            gameInput.Gameplay.SecondaryPress.started -= ctx => StartSecondary(ctx);
            gameInput.Gameplay.SecondaryPress.canceled -= ctx => EndSecondary(ctx);

            gameInput.Gameplay.Scroll.performed -= ctx => HandleScroll(ctx);
        }

        private void StartPrimary(InputAction.CallbackContext context)
        {
            touchCount += 1;
            PrimaryPosition = gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>();
            if (debug) Debug.Log("[+] Primary " + PrimaryPosition);
        }

        private void EndPrimary(InputAction.CallbackContext context)
        {
            touchCount -= 1;
            PrimaryPosition = gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>();
            if (debug) Debug.Log("[-] Primary " + PrimaryPosition);
            OnPrimaryUp?.Invoke();
        }

        private void StartSecondary(InputAction.CallbackContext context)
        {
            touchCount += 1;
            SecondaryPosition = gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>();
            if (debug) Debug.Log("[+] Secondary " + SecondaryPosition);
        }

        private void EndSecondary(InputAction.CallbackContext context)
        {
            touchCount -= 1;
            SecondaryPosition = gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>();
            if (debug) Debug.Log("[-] Secondary " + SecondaryPosition);
        }

        private void HandleScroll(InputAction.CallbackContext context)
        {
            float scrollDelta = context.ReadValue<Vector2>().y;
            OnZoom?.Invoke(scrollDelta);
            if (debug) Debug.Log($"Scroll Delta: {scrollDelta}");
            isZoom = !context.canceled;
        }

        private void Update()
        {
            if (touchCount > 0)
            {
                PrimaryDelta = PrimaryPosition;
                PrimaryPosition = gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>();
                OnDrag?.Invoke(PrimaryPosition);
            }

            if (touchCount > 1)
            {
                HandlePinchZoom();
                SecondaryDelta = SecondaryPosition;
                SecondaryPosition = gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>();
            }
        }

        private void HandlePinchZoom()
        {
            // Get current touch positions
            var touch1 = Touchscreen.current.touches[0];
            var touch2 = Touchscreen.current.touches[1];

            if (!touch1.isInProgress || !touch2.isInProgress) return;

            // Calculate the current pinch distance
            Vector2 touch1Pos = touch1.position.ReadValue();
            Vector2 touch2Pos = touch2.position.ReadValue();
            float currentPinchDistance = Vector2.Distance(touch1Pos, touch2Pos);

            // Compare with the previous pinch distance to calculate delta
            if (previousPinchDistance > 0)
            {
                float pinchDelta = currentPinchDistance - previousPinchDistance;
                OnZoom?.Invoke(pinchDelta * 0.01f); // Scale the delta if needed
                if (debug) Debug.Log($"Pinch Delta: {pinchDelta}");
            }

            // Update the previous pinch distance
            previousPinchDistance = currentPinchDistance;
        }

        private void LateUpdate()
        {
            // Reset pinch distance when no touches are active
            if (touchCount <= 1) previousPinchDistance = 0;
        }
    }
}