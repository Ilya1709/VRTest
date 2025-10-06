using System.Collections.Generic;
using UnityEngine;

public class BaseGameEvent : ScriptableObject
{}

[CreateAssetMenu(menuName = "GameEvents/GameEvent")]
public class GameEvent : BaseGameEvent
{
	private List<BaseEventListener> listeners = new List<BaseEventListener>();

	public void Raise()
	{
		Debug.Log($"EVENT: {name}");
		for (int i = listeners.Count - 1; i >= 0; i--)
			listeners[i].OnEventRaised();
	}

	public void RegisterListener(BaseEventListener listener)
	{ 
		listeners.Add(listener); 
	}

	public void UnregisterListener(BaseEventListener listener)
	{ 
		listeners.Remove(listener); 
	}

}
