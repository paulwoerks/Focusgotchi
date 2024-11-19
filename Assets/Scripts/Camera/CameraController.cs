using UnityEngine;
using Game.Management;
using Cinemachine;

namespace Game.Camera
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] float zoomStrength = .2f;
        [SerializeField] private float zoomSpeed = 0.1f;
        [SerializeField] private float minZoom = 5f;
        [SerializeField] private float maxZoom = 20f;

        [SerializeField] Vector2 mapBounds = new Vector2(5, 5);
        [SerializeField] CinemachineVirtualCamera virtualCamera;

        private Plane plane;
        private UnityEngine.Camera mainCamera;

        private float targetZoom; // Ziel-OrthographicSize
        private float zoomVelocity; // Referenz für SmoothDamp

        private Ray rayBefore, rayNow;

        #region Life Cycle
        void Awake()
        {
            mainCamera = UnityEngine.Camera.main;
            plane = new Plane(Vector3.up, transform.position); // Ebene initialisieren

            // Starte Zoom auf die aktuelle Orthographic Size der Kamera
            targetZoom = virtualCamera.m_Lens.Orthographic ? virtualCamera.m_Lens.OrthographicSize : virtualCamera.m_Lens.FieldOfView;
        }

        void OnEnable()
        {
            Singleton.InputReader.OnDrag += HandleDrag;
            Singleton.InputReader.OnZoom += HandleZoom;
        }

        void OnDisable()
        {
            Singleton.InputReader.OnDrag -= HandleDrag;
            Singleton.InputReader.OnZoom -= HandleZoom;
        }

        void Update()
        {
            SmoothZoom();
        }
        #endregion

        #region Zoom
        private void HandleZoom(float zoomDelta)
        {
            float delta = zoomDelta * zoomStrength;

            // Berechne das neue Ziel für den Zoom
            targetZoom = Mathf.Clamp(targetZoom - delta, minZoom, maxZoom);
        }

        private void SmoothZoom()
        {
            if (virtualCamera == null) return;

            bool isOrthographic = virtualCamera.m_Lens.Orthographic;
            float currentSize = isOrthographic ? virtualCamera.m_Lens.OrthographicSize : virtualCamera.m_Lens.FieldOfView;

            if (Mathf.Abs(currentSize - targetZoom) <= 0.01f) return;

            if (isOrthographic) HandleOrthographicZoom(currentSize);
            else HandlePerspectiveZoom(currentSize);
        }

        void HandleOrthographicZoom(float currentSize)
        {
            virtualCamera.m_Lens.OrthographicSize = Mathf.SmoothDamp(
                currentSize,
                targetZoom,
                ref zoomVelocity,
                zoomSpeed
            );
        }

        void HandlePerspectiveZoom(float currentSize)
        {
            virtualCamera.m_Lens.FieldOfView = Mathf.SmoothDamp(
                currentSize,
                targetZoom,
                ref zoomVelocity,
                zoomSpeed
            );
        }
        #endregion

        #region Drag
        void HandleDrag(Vector2 primaryPosition)
        {
            Vector3 delta = PlanePositionDelta(primaryPosition);
            if (debug) Debug.Log(delta);
            transform.Translate(delta, Space.World); // Bewege das GameObject

            ClampPosition();

            plane.SetNormalAndPosition(Vector3.up, transform.position);
        }

        void ClampPosition()
        {
            float xClamped = Mathf.Clamp(transform.localPosition.x, -mapBounds.x, mapBounds.x);
            float zClamped = Mathf.Clamp(transform.localPosition.z, -mapBounds.y, mapBounds.y);
            transform.localPosition = new Vector3(xClamped, transform.localPosition.y, zClamped);
        }
        #endregion

        private Vector3 PlanePositionDelta(Vector2 primaryPosition)
        {
            rayBefore = mainCamera.ScreenPointToRay(Singleton.InputReader.PrimaryDelta);
            rayNow = mainCamera.ScreenPointToRay(primaryPosition);

            if (plane.Raycast(rayBefore, out float enterBefore) && plane.Raycast(rayNow, out float enterNow))
                return rayBefore.GetPoint(enterBefore) - rayNow.GetPoint(enterNow);

            return Vector3.zero;
        }
    }
}