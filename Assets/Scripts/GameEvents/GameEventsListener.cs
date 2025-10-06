using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameEventsListener : BaseEventListener
{
    public GameEvent[] Events;

    private void OnEnable()
    {
        foreach (var Event in Events)
            Event?.RegisterListener(this);
    }

    private void OnDisable()
    {
        foreach (var Event in Events)
            Event?.UnregisterListener(this);
    }
}
