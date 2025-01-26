using UnityEngine;

namespace Game.Management
{
    [System.Serializable]
    public class SceneTransition
    {
        public SceneReference scene;
        public float time = 0f;
        public Color color = Color.black;
    }
}
