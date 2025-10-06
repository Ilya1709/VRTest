using UnityEngine;

public class GameEventVariantParamListener : MonoBehaviour
{
    public GameEventVariantParam Event;

    [SerializeField]
    public VariantEvent Response;
    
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

    public void OnEventRaised(object value)
    {
        Response.Invoke(value);
    }
}
