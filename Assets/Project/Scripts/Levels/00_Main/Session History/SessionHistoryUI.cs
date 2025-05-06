using System.Collections.Generic;
using Game.Data;
using Game.Services.Pooling;
using UnityEngine;

namespace Game.Levels.Main
{
    public class SessionHistoryUI : MonoBehaviour
    {
        [SerializeField] GameObject prefab;
        List<GameObject> sessionObjects = new();
        [SerializeField] Transform parent;
        [SerializeField] PoolerSO pooler;

        [SerializeField] SessionSO session;
        void OnEnable()
        {
            SetUI();
        }

        void OnDisable()
        {
            foreach (GameObject sessionObject in sessionObjects)
            {
                pooler.Despawn(sessionObject);
            }
            sessionObjects.Clear();
        }

        void SetUI()
        {
            foreach (SessionData session in session.SessionHistory)
            {
                GameObject sessionObject = pooler.Spawn(prefab, parent.position, Quaternion.identity, parent);
                sessionObject.GetComponent<SessionUI>().SetUI(session);
                sessionObject.transform.localScale = Vector3.one;
                sessionObjects.Add(sessionObject);
            }
        }
    }
}
