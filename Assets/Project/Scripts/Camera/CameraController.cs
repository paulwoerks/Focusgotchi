using UnityEngine;
using Cinemachine;
using Game.Services.Input;

namespace Game.Camera
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private bool debug = false;
        [SerializeField] InputReader inputReader;
        [SerializeField] private float zoomStrength = 0.15f;
        [SerializeField] private float zoomSpeed = 0.15f;
        [SerializeField] private float minZoom = 15f;
        [SerializeField] private float maxZoom = 35f;

        [SerializeField] private Vector2 maxBounds = new Vector2(8, 20);
        [SerializeField] private Vector2 minBounds = Vector2.zero;

        [SerializeField] private float boundsTolerance = 2f;

        [SerializeField] private CinemachineVirtualCamera virtualCamera;

        private Plane dragPlane;
        private UnityEngine.Camera mainCamera;

        private float targetZoom; // Target zoom level
        private float zoomVelocity; // For SmoothDamp reference

        private Vector2 ZoomBounds => maxBounds * ZoomProgress;
        private float ZoomProgress => (maxZoom - targetZoom) / minZoom;

        private Ray rayBefore, rayNow;

        #region Life Cycle
        private void Awake()
        {
            mainCamera = UnityEngine.Camera.main;
            dragPlane = new Plane(Vector3.up, transform.position);

            targetZoom = virtualCamera.m_Lens.Orthographic
                ? virtualCamera.m_Lens.OrthographicSize
                : virtualCamera.m_Lens.FieldOfView;
        }

        private void OnEnable()
        {
            inputReader.PrimaryEvent += HandleDrag;
            inputReader.ZoomEvent += HandleZoom;
        }

        private void OnDisable()
        {
            inputReader.PrimaryEvent -= HandleDrag;
            inputReader.ZoomEvent -= HandleZoom;
        }

        private void Update()
        {
            SmoothZoom();
            ClampPosition();
        }
        #endregion

        #region Zoom
        private void HandleZoom(float zoomDelta)
        {
            float delta = zoomDelta * zoomStrength;
            targetZoom = Mathf.Clamp(targetZoom - delta, minZoom, maxZoom);
        }

        private void SmoothZoom()
        {
            if (virtualCamera == null) return;

            bool isOrthographic = virtualCamera.m_Lens.Orthographic;
            float currentZoom = isOrthographic
                ? virtualCamera.m_Lens.OrthographicSize
                : virtualCamera.m_Lens.FieldOfView;

            if (Mathf.Abs(currentZoom - targetZoom) <= 0.01f) return;

            if (isOrthographic)
            {
                virtualCamera.m_Lens.OrthographicSize = Mathf.SmoothDamp(
                    currentZoom,
                    targetZoom,
                    ref zoomVelocity,
                    zoomSpeed
                );
            }
            else
            {
                virtualCamera.m_Lens.FieldOfView = Mathf.SmoothDamp(
                    currentZoom,
                    targetZoom,
                    ref zoomVelocity,
                    zoomSpeed
                );
            }
        }
        #endregion

        #region Drag
        private void HandleDrag()
        {
            Vector3 delta = GetDragDelta(inputReader.PrimaryPosition);
            if (debug) Debug.Log(delta);

            transform.Translate(delta, Space.World);

            // Update drag plane position
            dragPlane.SetNormalAndPosition(Vector3.up, transform.position);
        }

        private Vector3 GetDragDelta(Vector2 primaryPosition)
        {
            rayBefore = mainCamera.ScreenPointToRay(inputReader.PrimaryDelta);
            rayNow = mainCamera.ScreenPointToRay(primaryPosition);

            if (dragPlane.Raycast(rayBefore, out float enterBefore) && dragPlane.Raycast(rayNow, out float enterNow))
            {
                return rayBefore.GetPoint(enterBefore) - rayNow.GetPoint(enterNow);
            }

            return Vector3.zero;
        }
        #endregion

        #region Position Clamping
        private void ClampPosition()
        {
            Vector2 bounds = ZoomBounds + (ZoomProgress > 0f ? Vector2.one * boundsTolerance : Vector2.zero);

            Vector3 clampedPosition = new Vector3(
                Mathf.Clamp(transform.localPosition.x, -bounds.x, bounds.x),
                transform.localPosition.y,
                Mathf.Clamp(transform.localPosition.z, -bounds.y, bounds.y)
            );

            transform.localPosition = clampedPosition;
        }
        #endregion
    }
}