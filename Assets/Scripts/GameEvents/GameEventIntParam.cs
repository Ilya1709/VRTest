using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "GameEvents/GameEventIntParam")]
public class GameEventIntParam : BaseGameEvent
{
    private List<GameEventIntListenter> listeners = new List<GameEventIntListenter>();
    public void Raise(int value)
    {
        Debug.Log($"EVENT: {name}");
        for (int i = listeners.Count - 1; i >= 0; i--)
            listeners[i].OnEventRaised(value);
    }

    public void RegisterListener(GameEventIntListenter listener)
    {
        listeners.Add(listener);
    }

    public void UnregisterListener(GameEventIntListenter listener)
    {
        listeners.Remove(listener);
    }
}
