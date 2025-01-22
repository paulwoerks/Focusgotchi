using UnityEngine;

namespace Game
{
    public static class Utilities
    {
        public static float GetLookAtAngle(Vector3 fromPosition, Vector3 toPosition)
        {
            Vector3 direction = GetDirection(fromPosition, toPosition);
            return GetLookAtAngle(direction);
        }

        public static float GetLookAtAngle(Vector3 direction)
        {
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }

        public static Vector3 GetDirection(Vector3 fromPosition, Vector3 toPosition)
        {
            return toPosition - fromPosition;
        }

        public static bool IsOffScreen(Vector3 screenPosition, float borderSize = 0f)
        {
            return screenPosition.x <= borderSize || screenPosition.x >= Screen.width - borderSize || screenPosition.y <= borderSize || screenPosition.y >= Screen.height - borderSize;
        }
    }
}
