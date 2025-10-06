using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "GameEvents/GameEventStringParam")]
public class GameEventStringParam : BaseGameEvent
{
	private List<GameEventStringListenter> listeners = new List<GameEventStringListenter>();
	public void Raise(string value)
	{
		Debug.Log($"EVENT: {name}");
		for (int i = listeners.Count - 1; i >= 0; i--)
			listeners[i].OnEventRaised(value);
	}

	public void RegisterListener(GameEventStringListenter listener)
	{
		listeners.Add(listener);
	}

	public void UnregisterListener(GameEventStringListenter listener)
	{
		listeners.Remove(listener);
	}
}
