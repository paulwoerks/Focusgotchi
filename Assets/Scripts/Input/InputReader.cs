using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Input
{
    [CreateAssetMenu(fileName = "InputReader", menuName = "Data/Input Reader")]
    public class InputReader : ScriptableObject
    {
        [SerializeField] bool debug;
        [SerializeField] bool isPrimaryPressed;

        // Events
        public Action<bool> OnPrimaryPressed;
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
        }
        void OnDisable()
        {
            gameInput.Gameplay.Disable();
            gameInput.Gameplay.PrimaryPress.started -= ctx => StartPrimary(ctx);
            gameInput.Gameplay.PrimaryPress.canceled -= ctx => EndPrimary(ctx);
        }

        void StartPrimary(InputAction.CallbackContext context)
        {
            isPrimaryPressed = true;
            OnPrimaryPressed.Invoke(isPrimaryPressed);
            if (debug) Debug.Log("Down " + gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
        }

        void EndPrimary(InputAction.CallbackContext context)
        {
            isPrimaryPressed = false;
            OnPrimaryPressed.Invoke(isPrimaryPressed);
            if (debug) Debug.Log("Up " + gameInput.Gameplay.PrimaryPosition.ReadValue<Vector2>());
        }
    }
}