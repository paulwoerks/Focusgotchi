using System.Collections.Generic;
using Game.Data;
using Game.Management;
using UnityEngine;

namespace Game.Levels.Main
{
    public class SessionHistoryUI : MonoBehaviour
    {
        [SerializeField] GameObject prefab;
        List<GameObject> sessionObjects = new();
        [SerializeField] Transform parent;

        [SerializeField] SessionSO session;
        void OnEnable()
        {
            SetUI();
        }

        void OnDisable()
        {
            foreach (GameObject sessionObject in sessionObjects)
            {
                Singleton.Pooler.Despawn(sessionObject);
            }
            sessionObjects.Clear();
        }

        void SetUI()
        {
            foreach (SessionData session in session.SessionHistory)
            {
                GameObject sessionObject = Singleton.Pooler.Spawn(prefab, parent.position, Quaternion.identity, parent);
                sessionObject.GetComponent<SessionUI>().SetUI(session);
                sessionObject.transform.localScale = Vector3.one;
                sessionObjects.Add(sessionObject);
            }
        }
    }
}
