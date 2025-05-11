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

        public bool IsPrimaryPressed { get; private set; }
        public bool IsSecondaryPressed { get; private set; }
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
                    IsPrimaryPressed = true;
                    PrimaryPosition = gameInput.Gameplay.PrimaryDrag.ReadValue<Vector2>();
                    PrimaryDelta = PrimaryPosition;
                    PrimaryDownEvent.Invoke();
                    break;
                case InputActionPhase.Canceled:
                    IsPrimaryPressed = false;
                    previousPinchDistance = float.MaxValue;
                    PrimaryUpEvent.Invoke();
                    break;
            }
            if (debug) Debug.Log($"Primary: {context.phase} at {PrimaryPosition}");

        }
        public void OnPrimaryDrag(InputAction.CallbackContext context)
        {
            if (!IsPrimaryPressed || context.phase.Equals(InputActionPhase.Started) || context.phase.Equals(InputActionPhase.Canceled)) return;

            Vector2 newPosition = context.ReadValue<Vector2>();
            PrimaryDelta = newPosition - PrimaryPosition;
            PrimaryPosition = newPosition;
            PrimaryEvent.Invoke();
            CheckPinchZoom();
        }

        public void OnSecondary(InputAction.CallbackContext context)
        {
            switch (context.phase)
            {
                case InputActionPhase.Started:
                    IsSecondaryPressed = true;
                    SecondaryPosition = gameInput.Gameplay.SecondaryDrag.ReadValue<Vector2>();
                    SecondaryDelta = SecondaryPosition;
                    SecondaryDownEvent.Invoke();
                    break;
                case InputActionPhase.Canceled:
                    IsSecondaryPressed = false;
                    previousPinchDistance = float.MaxValue;
                    SecondaryUpEvent.Invoke();
                    break;
            }
            if (debug) Debug.Log($"Secondary: {context.phase} at {SecondaryPosition}");
        }

        public void OnSecondaryDrag(InputAction.CallbackContext context)
        {
            if (!IsSecondaryPressed || !context.phase.Equals(InputActionPhase.Performed)) return;

            Vector2 newPosition = context.ReadValue<Vector2>();
            SecondaryDelta = newPosition - SecondaryPosition;
            SecondaryPosition = newPosition;
            SecondaryEvent.Invoke();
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
            if (!IsPrimaryPressed || !IsSecondaryPressed) return;
            float currentDistance = Vector2.Distance(PrimaryPosition, SecondaryPosition);

            if (previousPinchDistance == float.MaxValue) previousPinchDistance = currentDistance;

            float delta = currentDistance - previousPinchDistance;

            float zoomModifier = 0.5f;

            if (Mathf.Abs(delta) > 0.01f) // optional: Threshold gegen Rauschen
            {
                delta *= zoomModifier;
                ZoomEvent.Invoke(delta);
                if (debug) Debug.Log($"Pinch delta: {delta}");
            }

            previousPinchDistance = currentDistance;
        }

        Plane plane = new(Vector3.up, Vector3.zero);

        public Vector3 GetWorldPosition(Vector2 screenPosition, Vector3 planePosition)
        {
            Ray ray = Camera.main.ScreenPointToRay(screenPosition);
            plane.SetNormalAndPosition(Vector3.up, planePosition);
            if (plane.Raycast(ray, out float enter))
            {
                return ray.GetPoint(enter);
            }
            return Vector3.zero;
        }
    }
}