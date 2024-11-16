using UnityEngine;

namespace Game
{
    public class HideOnRuntime : MonoBehaviour
    {
        void Awake()
        {
            gameObject.SetActive(false);
        }
    }
}
