using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "GameEvents/GameEventFloatParam")]
public class GameEventFloatParam : BaseGameEvent
{
    private List<GameEventFloatListenter> listeners = new List<GameEventFloatListenter>();
    public void Raise(float value)
    {
        Debug.Log($"EVENT: {name}");
        for (int i = listeners.Count - 1; i >= 0; i--)
            listeners[i].OnEventRaised(value);
    }

    public void RegisterListener(GameEventFloatListenter listener)
    {
        listeners.Add(listener);
    }

    public void UnregisterListener(GameEventFloatListenter listener)
    {
        listeners.Remove(listener);
    }
}
