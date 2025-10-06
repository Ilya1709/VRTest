using UnityEngine;

public class GameEventIntListenter : MonoBehaviour
{
    public GameEventIntParam Event;

    [SerializeField]
    public IntEvent Response;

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

    public void OnEventRaised(int value)
    {
        Response.Invoke(value);
    }
}
