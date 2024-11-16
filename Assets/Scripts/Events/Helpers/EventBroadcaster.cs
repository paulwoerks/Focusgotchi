using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Events.Helpers
{
    /// <summary>
    /// Broadcasts event from inspector, can be used from buttons etc.
    /// </summary>
    public class EventBroadcaster : MonoBehaviour
    {
        [SerializeField] EventType type;

        [ShowIf("type", EventType.Void)]
        [SerializeField] VoidEventSO voidEvent;

        [ShowIf("type", EventType.Boolean)]
        [SerializeField] BoolEventSO boolEvent;

        [ShowIf("type", EventType.Integer)]
        [SerializeField] IntEventSO intEvent;

        [ShowIf("type", EventType.Float)]
        [SerializeField] FloatEventSO floatEvent;

        [ShowIf("type", EventType.String)]
        [SerializeField] StringEventSO stringEvent;

        public void Invoke() => voidEvent?.Invoke();
        public void Invoke(bool value) => boolEvent?.Invoke(value);
        public void Invoke(int value) => intEvent?.Invoke(value);
        public void Invoke(float value) => floatEvent?.Invoke(value);
        public void Invoke(string value) => stringEvent?.Invoke(value);
    }
}
