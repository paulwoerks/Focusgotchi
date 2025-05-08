using UnityEngine;
using Cinemachine;
using Game.Services.Input;

namespace Game.Camera
{
    public class CameraController : MonoBehaviour
    {
        [Header("Input & Camera")]
        [SerializeField] private bool debug;
        [SerializeField] private InputReader inputReader;
        [SerializeField] private CinemachineVirtualCamera virtualCamera;

        [Header("Zoom Settings")]
        [SerializeField] private float zoomSpeed = 50f;
        [SerializeField] private float zoomLerpSpeed = 5f;
        [SerializeField] private float zoomCooldown = 0.3f;
        [SerializeField] private float minFOV = 15f;
        [SerializeField] private float maxFOV = 60f;
        [SerializeField] private float targetFOV = 40f;

        [Header("Drag Bounds")]
        [SerializeField] private bool useDragBounds = true;
        [SerializeField] private Vector2 boundsMin = new Vector2(-10f, -10f);
        [SerializeField] private Vector2 boundsMax = new Vector2(10f, 10f);

        private bool isZooming;
        private float zoomTimer;

        private void OnEnable()
        {
            inputReader.ZoomEvent += OnZoom;
            inputReader.PrimaryEvent += OnDrag;
        }

        private void OnDisable()
        {
            inputReader.ZoomEvent -= OnZoom;
            inputReader.PrimaryEvent -= OnDrag;
        }

        private void Update()
        {
            HandleZoom();
        }

        void HandleZoom()
        {
            if (virtualCamera != null)
            {
                virtualCamera.m_Lens.FieldOfView = Mathf.Lerp(
                    virtualCamera.m_Lens.FieldOfView,
                    targetFOV,
                    Time.deltaTime * zoomLerpSpeed
                );
            }

            if (isZooming)
            {
                zoomTimer -= Time.deltaTime;
                isZooming = zoomTimer > 0f;
            }
            else
            {
                if (targetFOV < minFOV) targetFOV = minFOV;
                else if (targetFOV > maxFOV) targetFOV = maxFOV;
            }
        }

        private void OnZoom(float zoomDelta)
        {
            if (virtualCamera == null) return;

            isZooming = true;
            zoomTimer = zoomCooldown;

            targetFOV -= zoomDelta * zoomSpeed * Time.deltaTime;
            targetFOV = Mathf.Clamp(targetFOV, minFOV - 3f, maxFOV + 3f);

            if (debug)
                Debug.Log($"Zoom input: {zoomDelta}, target FOV: {targetFOV}");
        }

        private void OnDrag()
        {
            if (inputReader.IsSecondaryPressed) return;

            Vector3 delta = GetDragDelta();
            Vector3 newPosition = transform.position + delta;

            if (useDragBounds)
            {
                newPosition.x = Mathf.Clamp(newPosition.x, boundsMin.x, boundsMax.x);
                newPosition.z = Mathf.Clamp(newPosition.z, boundsMin.y, boundsMax.y);
            }

            transform.position = newPosition;
        }

        private Vector3 GetDragDelta()
        {
            UnityEngine.Camera mainCamera = UnityEngine.Camera.main;

            Vector2 screenNow = inputReader.PrimaryPosition;
            Vector2 screenBefore = screenNow - inputReader.PrimaryDelta;

            Ray rayBefore = mainCamera.ScreenPointToRay(screenBefore);
            Ray rayNow = mainCamera.ScreenPointToRay(screenNow);

            Plane dragPlane = new Plane(Vector3.up, transform.position);

            if (dragPlane.Raycast(rayBefore, out float enterBefore) && dragPlane.Raycast(rayNow, out float enterNow))
            {
                return rayBefore.GetPoint(enterBefore) - rayNow.GetPoint(enterNow);
            }

            return Vector3.zero;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!useDragBounds) return;

            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Vector3 center = new Vector3(
                (boundsMin.x + boundsMax.x) / 2f,
                transform.position.y,
                (boundsMin.y + boundsMax.y) / 2f
            );

            Vector3 size = new Vector3(
                boundsMax.x - boundsMin.x,
                0.1f,
                boundsMax.y - boundsMin.y
            );

            Gizmos.DrawCube(center, size);

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(center, size);
        }
#endif
    }
}