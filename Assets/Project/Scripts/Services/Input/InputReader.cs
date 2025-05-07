using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Game.Services.Input
{
    [CreateAssetMenu(menuName = "Services/Input Reader")]
    public class InputReader : ScriptableObject, GameInput.IGameplayActions
    {
        [SerializeField] bool debug;
        public event UnityAction PrimaryDownEvent = delegate { };
        public event UnityAction PrimaryEvent = delegate { };
        public event UnityAction PrimaryUpEvent = delegate { };
        public event UnityAction SecondaryDownEvent = delegate { };
        public event UnityAction SecondaryEvent = delegate { };
        public event UnityAction SecondaryUpEvent = delegate { };

        public event UnityAction<float> ZoomEvent = delegate { };

        public Vector2 PrimaryPosition = default;
        public Vector2 PrimaryDelta = default;
        public Vector2 SecondaryPosition = default;
        public Vector2 SecondaryDelta = default;

        bool primaryActive = false;
        bool secondaryActive = false;
        private float previousPinchDistance = 0f;

        GameInput gameInput;


        private void OnEnable()
        {
            if (gameInput == null)
            {
                gameInput = new();
                gameInput.Gameplay.SetCallbacks(this);
                gameInput.Gameplay.Enable();
            }
        }

        private void OnDisable()
        {
            if (gameInput != null) gameInput.Gameplay.Disable();
        }

        public void OnPrimary(InputAction.CallbackContext context)
        {
            switch (context.phase)
            {
                case InputActionPhase.Started:
                    primaryActive = true;
                    PrimaryPosition = gameInput.Gameplay.PrimaryDrag.ReadValue<Vector2>();
                    PrimaryDownEvent.Invoke();
                    break;
                case InputActionPhase.Performed:
                    PrimaryEvent.Invoke();
                    break;
                case InputActionPhase.Canceled:
                    primaryActive = false;
                    PrimaryUpEvent.Invoke();
                    break;
            }
            if (debug) Debug.Log($"Primary: {context.phase} at {PrimaryPosition}");
            CheckPinchZoom();

        }
        public void OnPrimaryDrag(InputAction.CallbackContext context)
        {
            if (!context.phase.Equals(InputActionPhase.Performed)) return;

            Vector2 newPosition = context.ReadValue<Vector2>();
            PrimaryDelta = newPosition - PrimaryPosition;
            PrimaryPosition = newPosition;
        }

        public void OnSecondary(InputAction.CallbackContext context)
        {
            switch (context.phase)
            {
                case InputActionPhase.Started:
                    secondaryActive = true;
                    SecondaryPosition = gameInput.Gameplay.SecondaryDrag.ReadValue<Vector2>();
                    SecondaryDownEvent.Invoke();
                    break;
                case InputActionPhase.Performed:
                    SecondaryEvent.Invoke();
                    break;
                case InputActionPhase.Canceled:
                    secondaryActive = false;
                    SecondaryUpEvent.Invoke();
                    break;
            }
            if (debug) Debug.Log($"Secondary: {context.phase} at {SecondaryPosition}");
        }

        public void OnSecondaryDrag(InputAction.CallbackContext context)
        {
            if (!context.phase.Equals(InputActionPhase.Performed)) return;

            Vector2 newPosition = context.ReadValue<Vector2>();
            SecondaryDelta = newPosition - SecondaryPosition;
            SecondaryPosition = newPosition;
            CheckPinchZoom();
        }

        public void OnScroll(InputAction.CallbackContext context)
        {
            float zoomValue = 0f;
            if (!context.phase.Equals(InputActionPhase.Canceled))
            {
                zoomValue = context.ReadValue<Vector2>().y;
                ZoomEvent.Invoke(zoomValue);
            }

            if (debug) Debug.Log($"On Scroll: {zoomValue}");
        }

        private void CheckPinchZoom()
        {
            if (!primaryActive || !secondaryActive) return;

            float currentDistance = Vector2.Distance(PrimaryPosition, SecondaryPosition);
            float delta = currentDistance - previousPinchDistance;

            if (Mathf.Abs(delta) > 0.01f) // optional: Threshold gegen Rauschen
            {
                ZoomEvent.Invoke(delta);
                if (debug) Debug.Log($"Pinch delta: {delta}");
            }

            previousPinchDistance = currentDistance;
        }
    }
}