using UnityEngine;

namespace Game.Services.SceneManagement
{
    [System.Serializable]
    public class SceneTransition
    {
        public SceneReference scene;
        public float time = 0.2f;
        public Color color = Color.black;
    }
}
