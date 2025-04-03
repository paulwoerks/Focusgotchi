using UnityEngine;

namespace Game.Services.SceneManagement
{
    public class SceneTransitionTrigger : MonoBehaviour
    {
        [SerializeField] SceneTransition transition;

        public void Invoke()
        {
            ServiceRegistry.Scenes.StartTransition(transition);
        }
    }
}
