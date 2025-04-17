using UnityEngine;

[CreateAssetMenu(menuName = "Feedback/Vibration Handler")]
public class VibrationHandlerSO : ScriptableObject
{
    [SerializeField] bool isActive;
    Coroutine alarmRoutine;
    RuntimePlatform runtimePlatform;
    void Awake()
    {
        Vibration.Init();
        runtimePlatform = Application.platform;
    }

    public void OnSetHaptics(bool active)
    {
        isActive = active;
    }

    public void Alarm()
    {
        Vibrate();
    }

    public void Vibrate()
    {
        if (!isActive) return;
        switch (runtimePlatform)
        {
            case RuntimePlatform.IPhonePlayer:
                Vibration.Vibrate();
                break;
            case RuntimePlatform.Android:
                Vibration.Vibrate();
                break;
        }
    }

    /// <summary>Weak Boom</summary>
    public void Light()
    {
        if (!isActive) return;
        switch (runtimePlatform)
        {
            case RuntimePlatform.IPhonePlayer:
                Vibration.VibratePop();
                break;
            case RuntimePlatform.Android:
                Vibration.VibratePop();
                break;
        }
    }

    /// <summary>Strong Boom</summary>
    public void Heavy()
    {
        if (!isActive) return;
        switch (runtimePlatform)
        {
            case RuntimePlatform.IPhonePlayer:
                Vibration.VibratePeek();
                break;
            case RuntimePlatform.Android:
                Vibration.VibratePeek();
                break;
        }
    }

    /// <summary>iOS only</summary>
    public void OnSelectionChange()
    {
        if (!isActive) return;
        switch (runtimePlatform)
        {
            case RuntimePlatform.IPhonePlayer:
                Vibration.VibrateIOS_SelectionChanged();
                break;
            case RuntimePlatform.Android:
                // None
                break;
        }
    }

}
