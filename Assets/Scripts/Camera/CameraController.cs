using UnityEngine;
using Game.Input;

namespace Game.Camera
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] Vector2 mapBounds = new Vector2(10, 10);
        [SerializeField] InputReader inputReader;
        private Plane plane;
        private UnityEngine.Camera mainCamera;

        bool isPrimaryPressed;
        Vector2 lastPrimaryPosition;

        private Ray rayBefore, rayNow;

        #region Life Cycle
        void Awake()
        {
            mainCamera = UnityEngine.Camera.main;
            plane = new Plane(Vector3.up, transform.position); // Ebene initialisieren
        }

        void OnEnable()
        {
            inputReader.OnPrimaryPressed += PrimaryPressed;
        }

        void OnDisable()
        {
            inputReader.OnPrimaryPressed -= PrimaryPressed;
        }

        void Update()
        {
            if (isPrimaryPressed) HandleDrag();
        }
        #endregion

        void PrimaryPressed(bool isPressed)
        {
            isPrimaryPressed = isPressed;
            lastPrimaryPosition = inputReader.PrimaryPosition;
        }

        void HandleDrag()
        {
            Vector3 delta = PlanePositionDelta();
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

        private Vector3 PlanePositionDelta()
        {
            Vector2 primaryPosition = inputReader.PrimaryPosition;

            rayBefore = mainCamera.ScreenPointToRay(lastPrimaryPosition);
            rayNow = mainCamera.ScreenPointToRay(primaryPosition);

            lastPrimaryPosition = primaryPosition;

            if (plane.Raycast(rayBefore, out float enterBefore) && plane.Raycast(rayNow, out float enterNow))
                return rayBefore.GetPoint(enterBefore) - rayNow.GetPoint(enterNow);

            return Vector3.zero;
        }
    }
}