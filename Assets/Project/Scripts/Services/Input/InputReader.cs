using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Management.Input
{
    public class InputReader : MonoBehaviour
    {
        [SerializeField] bool debug;
        private float previousPinchDistance;
        // References
        [SerializeField] InputDataSO inputData;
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
            inputData.IncreaseTouchCount();
            inputData.SetPrimaryPosition(gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
            if (debug) Debug.Log("[+] Primary " + inputData.PrimaryPosition);
        }

        private void EndPrimary(InputAction.CallbackContext context)
        {
            inputData.ReduceTouchCount();
            inputData.SetPrimaryPosition(gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
            if (debug) Debug.Log("[-] Primary " + inputData.PrimaryPosition);
            inputData.OnPrimaryUp?.Invoke();
        }

        private void StartSecondary(InputAction.CallbackContext context)
        {
            inputData.IncreaseTouchCount();
            inputData.SetSecondaryPosition(gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>());
            if (debug) Debug.Log("[+] Secondary " + inputData.SecondaryPosition);
        }

        private void EndSecondary(InputAction.CallbackContext context)
        {
            inputData.ReduceTouchCount();
            inputData.SetSecondaryPosition(gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>());
            if (debug) Debug.Log("[-] Secondary " + inputData.SecondaryPosition);
        }

        private void HandleScroll(InputAction.CallbackContext context)
        {
            float scrollDelta = context.ReadValue<Vector2>().y;
            inputData.OnZoom?.Invoke(scrollDelta);
            if (debug) Debug.Log($"Scroll Delta: {scrollDelta}");
            inputData.SetHasZoom(!context.canceled);
        }

        private void Update()
        {
            if (inputData.TouchCount < 1) return;
            inputData.SetPrimaryDelta(inputData.PrimaryPosition);
            inputData.SetPrimaryPosition(gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
            inputData.OnDrag?.Invoke(inputData.PrimaryPosition);

            if (inputData.TouchCount < 2) return;
            HandlePinchZoom();
            inputData.SetSecondaryDelta(inputData.SecondaryPosition);
            inputData.SetSecondaryPosition(gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>());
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
                inputData.OnZoom?.Invoke(pinchDelta * 0.01f); // Scale the delta if needed
                if (debug) Debug.Log($"Pinch Delta: {pinchDelta}");
            }

            // Update the previous pinch distance
            previousPinchDistance = currentPinchDistance;
        }

        private void LateUpdate()
        {
            // Reset pinch distance when no touches are active
            if (inputData.TouchCount < 2) previousPinchDistance = 0;
        }
    }
}