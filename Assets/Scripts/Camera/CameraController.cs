using UnityEngine;
using Game.Input;

namespace Game.Camera
{
    public class CameraController : MonoBehaviour
    {
        //Transform camObj;
        Vector2 dragBounderies;
        Vector3 Delta1;

        protected Plane plane;
        void Start()
        {
            // Center Cam to 0,0,0 ( Base is (0, -100, 0);
            //camObj.position = Vector3.zero;
        }

        void Update()
        {
            // used to calculate drag position
            Delta1 = new Vector3(0, transform.position.y, 0);

            if (UnityEngine.Input.touchCount == 1)
            {
                Delta1 = PlanePositionDelta(UnityEngine.Input.GetTouch(0));
                plane.SetNormalAndPosition(transform.up, transform.position);

                if (UnityEngine.Input.GetTouch(0).phase == UnityEngine.TouchPhase.Moved)
                {

                    transform.Translate(Delta1, Space.World);

                    //camMaster.Translate(Delta1, Space.World);
                }
            }
        }

        #region Calculate Plane
        protected Vector3 PlanePositionDelta(Touch touch)
        {
            // not moved
            if (touch.phase != UnityEngine.TouchPhase.Moved)
            {
                return Vector3.zero;
            }

            // delta
            var rayBefore = UnityEngine.Camera.main.ScreenPointToRay(touch.position - touch.deltaPosition);
            var rayNow = UnityEngine.Camera.main.ScreenPointToRay(touch.position);
            if (plane.Raycast(rayBefore, out var enterBefore) && plane.Raycast(rayNow, out var enterNow))
            {
                return rayBefore.GetPoint(enterBefore) - rayNow.GetPoint(enterNow);
            }
            // not on plane
            return Vector3.zero;
        }

        protected Vector3 PlanePosition(Vector2 screenPos)
        {
            var rayNow = UnityEngine.Camera.main.ScreenPointToRay(screenPos);
            if (plane.Raycast(rayNow, out var enterNow))
            {
                return rayNow.GetPoint(enterNow);
            }
            return Vector3.zero;
        }
        #endregion
    }
}