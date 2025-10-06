using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventObjectListenter : MonoBehaviour
{
    public GameEventObjectParam Event;

    [SerializeField]
    public ObjectEvent Response;

    private void OnEnable()
    {
        Event.RegisterListener(this);
        Debug.LogError("pls kill me", this);
    }

    private void OnDisable()
    {
        Event.UnregisterListener(this);
    }

    public void OnEventRaised(Object data)
    {
        Response.Invoke(data);
    }
}
