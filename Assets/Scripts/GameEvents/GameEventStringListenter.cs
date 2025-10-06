using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventStringListenter : MonoBehaviour
{
    public GameEventStringParam Event;

    [SerializeField]
    public StringEvent Response;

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

    public void OnEventRaised(string value)
    {
        Response.Invoke(value);
    }
}
