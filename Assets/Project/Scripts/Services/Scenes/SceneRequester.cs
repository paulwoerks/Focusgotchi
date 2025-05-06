using UnityEngine;

namespace Game.Services
{
    public class SceneRequester : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] float duration = 0.2f;
        [SerializeField] Color fadeColor = Color.black;
        [SerializeField] SceneReference sceneToRequest;
        [Header("Broadcasting on ...")]
        [SerializeField] SceneRequestSO loadEvent;

        public void SendRequest()
        {
            if (debug) Debug.Log("Requesting " + sceneToRequest.SceneName);

            loadEvent.Invoke(sceneToRequest, duration, fadeColor);
        }
    }
}
