using UnityEngine;

public class ResetScale : MonoBehaviour
{
    Vector3 originalScale;
    void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        transform.localScale = originalScale;
    }
}
