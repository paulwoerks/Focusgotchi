using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Input
{
    [CreateAssetMenu(fileName = "InputReader", menuName = "Data/Input Reader")]
    public class InputReader : ScriptableObject
    {
        [SerializeField] bool debug;
        [SerializeField] int touchCount;

        // Events
        public Action<bool> OnPrimaryPressed;
        public Action<float> OnZoom;
        // Data
        public Vector2 PrimaryPosition => gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>();
        // References
        GameInput gameInput;
        void OnEnable()
        {
            gameInput ??= new();
            gameInput.Gameplay.Enable();

            gameInput.Gameplay.PrimaryPress.started += ctx => StartPrimary(ctx);
            gameInput.Gameplay.PrimaryPress.canceled += ctx => EndPrimary(ctx);
            gameInput.Gameplay.PrimaryPress.performed += ctx => OnPrimary(ctx);

            gameInput.Gameplay.SecondaryPress.started += ctx => StartSecondary(ctx);
            gameInput.Gameplay.SecondaryPress.canceled += ctx => EndSecondary(ctx);

            gameInput.Gameplay.Scroll.performed += ctx => HandleScroll(ctx);
        }
        void OnDisable()
        {
            gameInput.Gameplay.Disable();

            gameInput.Gameplay.PrimaryPress.started -= ctx => StartPrimary(ctx);
            gameInput.Gameplay.PrimaryPress.canceled -= ctx => EndPrimary(ctx);
            gameInput.Gameplay.PrimaryPress.performed -= ctx => OnPrimary(ctx);

            gameInput.Gameplay.SecondaryPress.started -= ctx => StartSecondary(ctx);
            gameInput.Gameplay.SecondaryPress.canceled -= ctx => EndSecondary(ctx);

            gameInput.Gameplay.Scroll.performed -= ctx => HandleScroll(ctx);
        }

        void StartPrimary(InputAction.CallbackContext context)
        {
            touchCount += 1;
            OnPrimaryPressed?.Invoke(true);
            if (debug) Debug.Log("[+] Primary " + gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
        }

        void EndPrimary(InputAction.CallbackContext context)
        {
            touchCount -= 1;
            OnPrimaryPressed?.Invoke(false);
            if (debug) Debug.Log("[-] Primary " + gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
        }

        void OnPrimary(InputAction.CallbackContext context)
        {
            Debug.Log("Touuuuuch");
        }

        void StartSecondary(InputAction.CallbackContext context)
        {
            touchCount += 1;
            if (debug) Debug.Log("[+] Secondary " + gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
        }

        void EndSecondary(InputAction.CallbackContext context)
        {
            touchCount -= 1;
            if (debug) Debug.Log("[-] Secondary " + gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
        }

        private void HandleScroll(InputAction.CallbackContext context)
        {
            float scrollDelta = context.ReadValue<Vector2>().y;
            OnZoom?.Invoke(scrollDelta);
            if (debug) Debug.Log($"Scroll Delta: {scrollDelta}");
        }
    }
}