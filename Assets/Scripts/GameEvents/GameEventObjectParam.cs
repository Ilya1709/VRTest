using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "GameEvents/GameEventObjectParam")]
public class GameEventObjectParam : BaseGameEvent
{
	private List<GameEventObjectListenter> listeners = new List<GameEventObjectListenter>();

	public void Raise(Object data)
	{
		Debug.Log(name + "Raised!");
		for (int i = listeners.Count - 1; i >= 0; i--)
			listeners[i].OnEventRaised(data);
	}

	public void RegisterListener(GameEventObjectListenter listener)
	{
		listeners.Add(listener);
	}

	public void UnregisterListener(GameEventObjectListenter listener)
	{
		listeners.Remove(listener);
	}
}
