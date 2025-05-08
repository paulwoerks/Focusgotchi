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
        private float _zoomLerpSpeed;
        [SerializeField] private float zoomSnapBackSpeed = 0.3f;
        [SerializeField] private float zoomCooldown = 0.3f;
        [SerializeField] private float minFOV = 15f;
        [SerializeField] private float maxFOV = 60f;
        [SerializeField] private float targetFOV = 40f;

        [Header("Drag Bounds")]
        [SerializeField] private bool useDragBounds = true;
        [SerializeField] private Vector2 boundsMin = new Vector2(-10f, -10f);
        [SerializeField] private Vector2 boundsMax = new Vector2(10f, 10f);
        [SerializeField] private float dragOverhang = 3f;
        [SerializeField] private float dragSnapSpeed = 5f;

        private bool isZooming;
        private float zoomTimer;
        private bool isDragging;
        private bool isSnappingBack;
        private Vector3 targetSnapPosition;
        private Vector2 lastDragScreenPosition;
        private bool dragJustStarted;
        private Vector3 dragVelocity;
        [SerializeField] private float inertiaDamping = 5f; // Wie schnell das Nachgleiten abklingt


        private void OnEnable()
        {
            inputReader.ZoomEvent += OnZoom;
            inputReader.PrimaryEvent += OnDrag;
            inputReader.PrimaryUpEvent += OnDragEnd;
        }

        private void OnDisable()
        {
            inputReader.ZoomEvent -= OnZoom;
            inputReader.PrimaryEvent -= OnDrag;
            inputReader.PrimaryUpEvent -= OnDragEnd;

        }

        private void Update()
        {
            HandleZoom();
            HandleSnapBack();
            HandleInertia();
        }

        void HandleZoom()
        {
            if (virtualCamera != null)
            {
                virtualCamera.m_Lens.FieldOfView = Mathf.Lerp(
                    virtualCamera.m_Lens.FieldOfView,
                    targetFOV,
                    Time.deltaTime * _zoomLerpSpeed
                );
            }

            if (isZooming)
            {
                _zoomLerpSpeed = zoomLerpSpeed;
                zoomTimer -= Time.deltaTime;
                isZooming = zoomTimer > 0f;
            }
            else
            {
                if (targetFOV < minFOV) targetFOV = minFOV;
                else if (targetFOV > maxFOV) targetFOV = maxFOV;
                _zoomLerpSpeed = zoomSnapBackSpeed;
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

            if (!isDragging)
            {
                isDragging = true;
                isSnappingBack = false;
                dragJustStarted = true;
                dragVelocity = Vector3.zero;
            }

            if (dragJustStarted)
            {
                lastDragScreenPosition = inputReader.PrimaryPosition;
                dragJustStarted = false;
                return;
            }

            Vector3 delta = GetDragDelta(lastDragScreenPosition, inputReader.PrimaryPosition);
            lastDragScreenPosition = inputReader.PrimaryPosition;

            // Speichere aktuelle Bewegung für Inertia
            dragVelocity = delta / Time.deltaTime;

            Vector3 newPosition = transform.position + delta;

            if (useDragBounds)
            {
                newPosition.x = Mathf.Clamp(newPosition.x, boundsMin.x - dragOverhang, boundsMax.x + dragOverhang);
                newPosition.z = Mathf.Clamp(newPosition.z, boundsMin.y - dragOverhang, boundsMax.y + dragOverhang);
            }

            transform.position = newPosition;
        }

        // In OnDragEnd():
        private void OnDragEnd()
        {
            isDragging = false;
            dragJustStarted = false;

            if (!useDragBounds) return;

            Vector3 currentPos = transform.position;

            float clampedX = Mathf.Clamp(currentPos.x, boundsMin.x, boundsMax.x);
            float clampedZ = Mathf.Clamp(currentPos.z, boundsMin.y, boundsMax.y);

            if (!Mathf.Approximately(currentPos.x, clampedX) || !Mathf.Approximately(currentPos.z, clampedZ))
            {
                targetSnapPosition = new Vector3(clampedX, currentPos.y, clampedZ);
                isSnappingBack = true;
            }
        }

        // Neue Methode:
        private void HandleInertia()
        {
            if (isDragging || isSnappingBack || dragVelocity.magnitude < 0.01f)
                return;

            Vector3 delta = dragVelocity * Time.deltaTime;

            Vector3 newPosition = transform.position + delta;

            if (useDragBounds)
            {
                newPosition.x = Mathf.Clamp(newPosition.x, boundsMin.x - dragOverhang, boundsMax.x + dragOverhang);
                newPosition.z = Mathf.Clamp(newPosition.z, boundsMin.y - dragOverhang, boundsMax.y + dragOverhang);
            }

            transform.position = newPosition;

            // Allmählich abbremsen
            dragVelocity = Vector3.Lerp(dragVelocity, Vector3.zero, Time.deltaTime * inertiaDamping);

            // Wenn Geschwindigkeit gegen 0 geht, vollständig stoppen
            if (dragVelocity.magnitude < 0.01f)
                dragVelocity = Vector3.zero;
        }

        private void HandleSnapBack()
        {
            if (!useDragBounds || !isSnappingBack) return;

            transform.position = Vector3.Lerp(transform.position, targetSnapPosition, Time.deltaTime * dragSnapSpeed);

            if (Vector3.Distance(transform.position, targetSnapPosition) < 0.01f)
            {
                transform.position = targetSnapPosition;
                isSnappingBack = false;
            }
        }


        private Vector3 GetDragDelta(Vector2 screenBefore, Vector2 screenNow)
        {
            UnityEngine.Camera mainCamera = UnityEngine.Camera.main;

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