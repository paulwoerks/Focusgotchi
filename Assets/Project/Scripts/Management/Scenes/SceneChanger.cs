using UnityEngine;

namespace Game.Management
{
    public class SceneChanger : MonoBehaviour
    {
        [SerializeField] SceneTransition value;

        public void Invoke()
        {
            Singleton.SceneHandler.StartTransition(value);
        }


    }
}
