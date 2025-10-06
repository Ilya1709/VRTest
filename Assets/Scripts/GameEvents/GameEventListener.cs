using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameEventListener : BaseEventListener
{
    public GameEvent Event;


    private void OnEnable()
    { 
        Event?.RegisterListener(this); 
    }

    private void OnDisable()
    { 
        Event?.UnregisterListener(this); 
    }

}
