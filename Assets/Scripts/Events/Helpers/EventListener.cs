using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.Events;

namespace Game.Events.Helpers
{
    public class EventListener : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] bool updateOnStart;

        [SerializeField] EventType inputType;

        [Header("Listening to ...")]
        [ShowIf("inputType", EventType.Void)]
        [SerializeField] VoidEventSO voidEvent;

        [ShowIf("inputType", EventType.Boolean)]
        [SerializeField] BoolEventSO boolEvent;

        [ShowIf("inputType", EventType.Integer)]
        [SerializeField] IntEventSO intEvent;

        [ShowIf("inputType", EventType.Float)]
        [SerializeField] FloatEventSO floatEvent;

        [ShowIf("inputType", EventType.String)]
        [SerializeField] StringEventSO stringEvent;

        [Header("Output")]
        [SerializeField] EventType outputType;

        [ShowIf("outputType", EventType.Void)]
        [SerializeField] UnityEvent OnVoid;

        [ShowIf("outputType", EventType.Boolean)]
        [SerializeField] bool inverse;
        [ShowIf("outputType", EventType.Boolean)]
        [SerializeField] UnityEvent<bool> OnBool;
        [ShowIf("outputType", EventType.Boolean)]
        [SerializeField] UnityEvent OnTrue;
        [ShowIf("outputType", EventType.Boolean)]
        [SerializeField] UnityEvent OnFalse;

        [ShowIf("outputType", EventType.Integer)]
        [SerializeField] UnityEvent<int> OnInt;

        [ShowIf("outputType", EventType.Float)]
        [SerializeField] UnityEvent<float> OnFloat;

        [ShowIf("outputType", EventType.String)]
        [SerializeField] string text = "{value}";
        [ShowIf("outputType", EventType.String)]
        [SerializeField] UnityEvent<string> OnString;

        void OnEnable()
        {
            Subscribe();
        }

        void OnDisable()
        {
            Unsubscribe();
        }

        void Start()
        {
            if (updateOnStart)
            {
                switch (inputType)
                {
                    case EventType.Void:
                        OnVoid.Invoke();
                        break;
                    case EventType.Boolean:
                        if (outputType.Equals(inputType)) OnDecideBool(boolEvent.Value);
                        else if (outputType.Equals(EventType.Void)) OnVoid.Invoke();
                        break;
                    case EventType.Integer:
                        int intValue = intEvent.Value;
                        if (outputType.Equals(inputType)) OnInt.Invoke(intValue);
                        else if (outputType.Equals(EventType.String)) OnConvertString(intValue);
                        else if (outputType.Equals(EventType.Void)) OnVoid.Invoke();
                        break;
                    case EventType.Float:
                        float floatValue = floatEvent.Value;
                        if (outputType.Equals(inputType)) OnFloat.Invoke(floatValue);
                        else if (outputType.Equals(EventType.String)) OnConvertString(floatValue);
                        else if (outputType.Equals(EventType.Void)) OnVoid.Invoke();
                        break;
                    case EventType.String:
                        if (outputType.Equals(inputType)) OnString.Invoke(stringEvent.Value);
                        else if (outputType.Equals(EventType.Void)) OnVoid.Invoke();
                        break;
                }
            }
        }

        public void Subscribe()
        {
            switch (inputType)
            {
                case EventType.Void:
                    voidEvent.Subscribe(OnVoid.Invoke, gameObject);
                    break;
                case EventType.Boolean:
                    if (outputType.Equals(inputType)) boolEvent.Subscribe(OnDecideBool, gameObject);
                    else if (outputType.Equals(EventType.Void)) intEvent.Subscribe(OnConvertVoid, gameObject);
                    break;
                case EventType.Integer:
                    if (outputType.Equals(inputType)) intEvent.Subscribe(OnInt.Invoke, gameObject);
                    else if (outputType.Equals(EventType.String)) intEvent.Subscribe(OnConvertString, gameObject);
                    else if (outputType.Equals(EventType.Void)) intEvent.Subscribe(OnConvertVoid, gameObject);
                    break;
                case EventType.Float:
                    if (outputType.Equals(inputType)) floatEvent.Subscribe(OnFloat.Invoke, gameObject);
                    else if (outputType.Equals(EventType.String)) floatEvent.Subscribe(OnConvertString, gameObject);
                    else if (outputType.Equals(EventType.Void)) floatEvent.Subscribe(OnConvertVoid, gameObject);
                    break;
                case EventType.String:
                    if (outputType.Equals(inputType)) stringEvent.Subscribe(OnString.Invoke, gameObject);
                    else if (outputType.Equals(EventType.Void)) stringEvent.Subscribe(OnConvertVoid, gameObject);
                    break;
            }
        }

        public void Unsubscribe()
        {
            switch (inputType)
            {
                case EventType.Void:
                    voidEvent.Unsubscribe(OnVoid.Invoke, this);
                    break;
                case EventType.Boolean:
                    boolEvent.Unsubscribe(OnDecideBool, this);
                    break;
                case EventType.Integer:
                    if (outputType.Equals(inputType)) intEvent.Unsubscribe(OnInt.Invoke, this);
                    else if (outputType.Equals(EventType.String)) intEvent.Unsubscribe(OnConvertString, this);
                    break;
                case EventType.Float:
                    if (outputType.Equals(inputType)) floatEvent.Unsubscribe(OnFloat.Invoke, this);
                    else if (outputType.Equals(EventType.String)) floatEvent.Unsubscribe(OnConvertString, this);
                    break;
                case EventType.String:
                    stringEvent.Unsubscribe(OnString.Invoke, this);
                    break;
            }
        }

        void OnDecideBool(bool isTrue)
        {
            if (inverse) isTrue = !isTrue;
            if (debug) Debug.Log(isTrue);
            OnBool.Invoke(isTrue);
            UnityEvent boolEvent = isTrue ? OnTrue : OnFalse;
            boolEvent.Invoke();
        }
        void OnConvertVoid<T>(T _) => OnVoid.Invoke();
        void OnConvertString<T>(T value) => OnConvertString(value.ToString());

        void OnConvertString(string inputText)
        {
            string[] txt = text.Split("{value}");
            string outputText = $"{txt[0]}{inputText}";
            if (txt.Length >= 2) outputText += txt[1];
            OnString.Invoke(outputText);
        }
    }
}
