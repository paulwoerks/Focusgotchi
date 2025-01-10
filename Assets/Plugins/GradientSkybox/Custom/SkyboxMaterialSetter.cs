using UnityEngine;

namespace Game
{
    public class SkyboxMaterialSetter : MonoBehaviour
    {
        [SerializeField] Material material;
        // Start is called before the first frame update
        void OnEnable()
        {
            RenderSettings.skybox = material;
        }
    }
}
