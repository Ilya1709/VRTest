using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventFloatListenter : MonoBehaviour
{
    public GameEventFloatParam Event;

    [SerializeField]
    public FloatEvent Response;

    private void OnEnable()
    {
        if (Event)
            Event.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (Event)
            Event.UnregisterListener(this);
    }

    public void OnEventRaised(float value)
    {
        Response.Invoke(value);
    }
}
