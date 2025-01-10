using UnityEngine;
using UnityEngine.EventSystems;

#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif



///////////////////////////////////////////////////////////////////////////////////////////////////////
/*
    InputHandler, big fat workaround for the current thing (InputSystem 2)
*/
///////////////////////////////////////////////////////////////////////////////////////////////////////

namespace MagicIconCreator
{

    public static class InputHandler
    {
        public static void SetInputModule()
        {

#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)
            GameObject evSys = GameObject.Find("EventSystem");
            evSys.GetComponent<StandaloneInputModule>().enabled = false;
            evSys.AddComponent<InputSystemUIInputModule>();
#endif
        }

        public static Vector3 GetMousePos()
        {

#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)
            return Mouse.current.position.ReadValue();
#else
            return Input.mousePosition;
#endif

        }



        public static bool GetMouseButton(int which)
        {

#if (ENABLE_INPUT_SYSTEM &&  !ENABLE_LEGACY_INPUT_MANAGER)

            switch(which)
            {
                case 0: return  Mouse.current.leftButton.isPressed;
                case 1: return  Mouse.current.rightButton.isPressed;
                default: return Mouse.current.middleButton.isPressed;
            }

#else
            return Input.GetMouseButton(which);
#endif


        }


        public static float GetMouseDeltaX()
        {
#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)
            return Mouse.current.delta.x.ReadValue()*0.05f;
#else
        return Input.GetAxis("Mouse X");
#endif
        }


        public static float GetMouseDeltaY()
        {
#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)
            return Mouse.current.delta.y.ReadValue() * 0.05f;
#else
        return Input.GetAxis("Mouse Y");
#endif
        }


        public static bool LeftCtrlPressed()
        {
#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)
            return Keyboard.current[Key.LeftCtrl].isPressed;
#else
        return Input.GetKey(KeyCode.LeftControl);
#endif
        }


        public static bool LeftShiftPressed()
        {
#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)
            return Keyboard.current[Key.LeftShift].isPressed;
#else
        return Input.GetKey(KeyCode.LeftShift);
#endif
        }


        public static bool EscPressed()
        {
#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)
            return Keyboard.current[Key.Escape].isPressed;
#else
        return Input.GetKey(KeyCode.Escape);
#endif
        }



        public static float GetMouseWheel()
        {
#if (ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER)

            return Mouse.current.scroll.ReadValue().y;
#else

            return Input.GetAxis("Mouse ScrollWheel");
#endif
        }









    }
}