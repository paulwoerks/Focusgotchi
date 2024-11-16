using UnityEngine;
using UnityEngine.InputSystem;
using Game.Input;
using Codice.CM.Client.Differences;

namespace Game.Camera
{
    public class CameraController : MonoBehaviour
    {
        Transform camObj;
        Vector2 dragBounderies;
        Vector3 Delta1;
        void Start()
        {
            // Center Cam to 0,0,0 ( Base is (0, -100, 0);
            camObj.position = Vector3.zero;
        }

        void Update()
        {
            #region Calculate relative values
            // Not completed
            _dragBoundaries = dragBoundaries;

            // Calculate snap radius in relation to the camera zoom. More zoom means more radius to feel right.
            _snapRadius = camHolder.localPosition.y * snapRadius / 10f + 1.5f;

            // used to calculate drag position
            Delta1 = new Vector3(0, transform.position.y, 0);
            #endregion

            #region Detect Drag

            if (UnityEngine.Input.touchCount == 1)
            {
                Delta1 = PlanePositionDelta(UnityEngine.Input.GetTouch(0));
                Plane.SetNormalAndPosition(transform.up, transform.position);

                if (UnityEngine.Input.GetTouch(0).phase == UnityEngine.TouchPhase.Moved)
                {

                    focalPoint.Translate(Delta1, Space.World);

                    camMaster.Translate(Delta1, Space.World);
                }

                if (Input.GetTouch(0).phase == TouchPhase.Ended)
                {
                    if (Vector3.Distance(focalPoint.position, centerPoint.position) < _snapRadius)
                    {
                        SetSnap(true);
                    }
                }
            }
            #endregion
        }

        private void LateUpdate()
        {
            #region Boundaries
            if (canMove)
            {
                if (focalPoint.position.x > _dragBoundaries.x + centerPoint.position.x)
                {
                    focalPoint.position = new Vector3(_dragBoundaries.x + centerPoint.position.x, focalPoint.position.y, focalPoint.position.z);
                    camMaster.position = new Vector3(_dragBoundaries.x + centerPoint.position.x, camMaster.position.y, camMaster.position.z);
                }
                if (focalPoint.position.x < -_dragBoundaries.x + centerPoint.position.x)
                {
                    focalPoint.position = new Vector3(-_dragBoundaries.x + centerPoint.position.x, focalPoint.position.y, focalPoint.position.z);
                    camMaster.position = new Vector3(-_dragBoundaries.x + centerPoint.position.x, camMaster.position.y, camMaster.position.z);
                }

                if (focalPoint.position.z > _dragBoundaries.y + centerPoint.position.z)
                {
                    focalPoint.position = new Vector3(focalPoint.position.x, focalPoint.position.y, _dragBoundaries.y + centerPoint.position.z);
                    camMaster.position = new Vector3(camMaster.position.x, camMaster.position.y, _dragBoundaries.y + centerPoint.position.z);
                }
                if (focalPoint.position.z < -_dragBoundaries.y + centerPoint.position.z)
                {
                    focalPoint.position = new Vector3(focalPoint.position.x, focalPoint.position.y, -_dragBoundaries.y + centerPoint.position.z);
                    camMaster.position = new Vector3(camMaster.position.x, camMaster.position.y, -_dragBoundaries.y + centerPoint.position.z);
                }

                if (isSnapped && focalPoint.position != centerPoint.position)
                {
                    focalPoint.position = Vector3.Lerp(focalPoint.position, new Vector3(centerPoint.position.x, centerPoint.position.y, centerPoint.position.z), snapTime);
                    camMaster.position = Vector3.Lerp(camMaster.position, new Vector3(centerPoint.position.x, centerPoint.position.y, centerPoint.position.z), snapTime);
                }
            }
            #endregion
        }
#endregion

        public void OnSetSnap()
        {
            if (!canMove) { this.LogEvent(onCenterView, EventAction.GetRaised, "Snap is blocked, cannot move"); return; }
            this.LogEvent(onCenterView, EventAction.GetRaised, "Camera is snapped to Character");
            SetSnap(true);
        }

        #region SetSnap
        public void SetSnap(bool snap)
        {
            StopCoroutine(SaveSnapTimer());
            isSnapped = snap;
            if (snapSaved)
            {
                //Debug.Log("- SNAP: Saved: " + _isSnapped);
                isSnapped = _isSnapped;
                snapSaved = false;
            }

            if (isSnapped)
            {
                //Debug.Log("SNAP: TRUE");
                Delta1 = centerPoint.position;
                return;
            }
            else
            {
                //Debug.Log("SNAP: FALSE");
                Plane.SetNormalAndPosition(transform.up, transform.position);
                return;
            }
        }

        public void SaveSnap()
        {
            //Debug.Log("+ SNAP: Save " + isSnapped);
            _isSnapped = isSnapped;
            snapSaved = true;
            // Resets save after 2 seconds
            StartCoroutine(SaveSnapTimer());
        }
        #endregion

        IEnumerator SaveSnapTimer()
        {
            yield return new WaitForSecondsRealtime(2f);
            //Debug.Log("- SNAP: TIMER FALSE");
            _isSnapped = false;
            snapSaved = false;
        }

        #region Drag Verification
        IEnumerator VerifyDrag()
        {
            verifying = true;
            yield return new WaitForSecondsRealtime(0.15f);
            if (Input.touchCount == 1)
            {
                SetSnap(false);
            }
            verifying = false;
        }
        #endregion

        #region Calculate Plane
        protected Vector3 PlanePositionDelta(Touch touch)
        {
            // not moved
            if (touch.phase != TouchPhase.Moved)
            {
                return Vector3.zero;
            }

            // delta
            var rayBefore = camMain.ScreenPointToRay(touch.position - touch.deltaPosition);
            var rayNow = camMain.ScreenPointToRay(touch.position);
            if (Plane.Raycast(rayBefore, out var enterBefore) && Plane.Raycast(rayNow, out var enterNow))
            {
                return rayBefore.GetPoint(enterBefore) - rayNow.GetPoint(enterNow);
            }
            // not on plane
            return Vector3.zero;
        }

        protected Vector3 PlanePosition(Vector2 screenPos)
        {
            var rayNow = camMain.ScreenPointToRay(screenPos);
            if (Plane.Raycast(rayNow, out var enterNow))
            {
                return rayNow.GetPoint(enterNow);
            }
            return Vector3.zero;
        }
        #endregion

        #region Set Can Move
        public void CanMove(bool canMove)
        {
            this.Log("Canmove = " + canMove);
            #region Snap
            if (stateCounter > 1)
            {
                // unsnap so that it wont be stuck in an old snap detection when the camera is moved meanwhile
                //SetSnap(false);
            }
            // To start Snapped, we have to set it initialized after the second call. This prevents the first call from setting it unsnapped when starting the camera
            stateCounter++;
            #endregion

            this.canMove = canMove;
        }
        #endregion

        #region Change Boundaries
        public void SwitchBoundaries()
        {
            if (centerPoint == player)
            {
                centerPoint = baseCenter;
            }
            else
            {
                centerPoint = player;
            }
        }
        #endregion
    }