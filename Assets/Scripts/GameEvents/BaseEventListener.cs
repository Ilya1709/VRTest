using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BaseEventNotificator : MonoBehaviour
{
    public event EventHandler EventTriggered; 
    protected virtual void OnEventTriggered()
    {
        // Safely raise the event for all subscribers
        EventTriggered?.Invoke(this);
    }
    
}

public delegate void EventHandler(object sender);

public class BaseEventListener<T0>: BaseEventNotificator
{
    public UnityEvent<T0> Response;

    public virtual void OnEventRaised(T0 p)
    {
            Response.Invoke(p);
            base.OnEventTriggered();
    }
}

public class BaseEventListener: BaseEventNotificator
{
    public UnityEvent Response;

    public void OnEventRaised()
    {
        Response.Invoke();
        base.OnEventTriggered();
    }
}
