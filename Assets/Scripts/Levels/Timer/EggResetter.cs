using System.Collections;
using System.Collections.Generic;
using Game;
using UnityEngine;

public class EggResetter : MonoBehaviour
{
    [SerializeField] FocusSO focus;

    void Awake()
    {
        focus.Reset();
    }

    void Start()
    {
        focus.SetStartTime(5);
    }
}
