using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Management.Input
{
    public class InputReader : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] int touchCount;
        bool isZoom;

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
        GameInput gameInput;
        void OnEnable()
        {
            gameInput ??= new();
            gameInput.Gameplay.Enable();

            gameInput.Gameplay.PrimaryPress.started += ctx => StartPrimary(ctx);
            gameInput.Gameplay.PrimaryPress.canceled += ctx => EndPrimary(ctx);

            gameInput.Gameplay.SecondaryPress.started += ctx => StartSecondary(ctx);
            gameInput.Gameplay.SecondaryPress.canceled += ctx => EndSecondary(ctx);

            gameInput.Gameplay.Scroll.performed += ctx => HandleScroll(ctx);
        }
        void OnDisable()
        {
            gameInput.Gameplay.Disable();

            gameInput.Gameplay.PrimaryPress.started -= ctx => StartPrimary(ctx);
            gameInput.Gameplay.PrimaryPress.canceled -= ctx => EndPrimary(ctx);

            gameInput.Gameplay.SecondaryPress.started -= ctx => StartSecondary(ctx);
            gameInput.Gameplay.SecondaryPress.canceled -= ctx => EndSecondary(ctx);

            gameInput.Gameplay.Scroll.performed -= ctx => HandleScroll(ctx);
        }

        void StartPrimary(InputAction.CallbackContext context)
        {
            touchCount += 1;
            PrimaryPosition = gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>();
            if (debug) Debug.Log("[+] Primary " + gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
        }

        void EndPrimary(InputAction.CallbackContext context)
        {
            touchCount -= 1;
            PrimaryPosition = gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>();
            if (debug) Debug.Log("[-] Primary " + gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
            OnPrimaryUp?.Invoke();
        }

        void StartSecondary(InputAction.CallbackContext context)
        {
            touchCount += 1;
            SecondaryPosition = gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>();
            if (debug) Debug.Log("[+] Secondary " + gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>());
        }

        void EndSecondary(InputAction.CallbackContext context)
        {
            touchCount -= 1;
            SecondaryPosition = gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>();
            if (debug) Debug.Log("[-] Secondary " + gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>());
        }

        private void HandleScroll(InputAction.CallbackContext context)
        {
            float scrollDelta = context.ReadValue<Vector2>().y;
            OnZoom?.Invoke(scrollDelta);
            if (debug) Debug.Log($"Scroll Delta: {scrollDelta}");
            isZoom = !context.canceled;
        }

        void Update()
        {
            if (touchCount > 0)
            {
                PrimaryDelta = PrimaryPosition;
                PrimaryPosition = gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>();
                OnDrag?.Invoke(PrimaryPosition);
            }

            if (touchCount > 1)
            {
                SecondaryDelta = SecondaryPosition;
                SecondaryPosition = gameInput.Gameplay.SecondaryPosition.ReadValue<Vector2>();
            }
        }
    }
}