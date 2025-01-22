using UnityEngine;
using System.Collections;
using Game.Events.Helpers;

namespace Game
{
    public class DebugUI : MonoBehaviour
    {
        [SerializeField] EventListener eventListener;

        void OnEnable()
        {
            StartCoroutine(FramerateUpdater());
        }

        void OnDisable()
        {
            StopAllCoroutines();
        }

        IEnumerator FramerateUpdater()
        {
            while (true)
            {
                int frameRate = (int)(1f / Time.deltaTime);
                eventListener.OnString.Invoke($"{frameRate}\nFPS");
                yield return new WaitForSecondsRealtime(.25f);
            }
        }
    }
}
