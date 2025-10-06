using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "GameEvents/GameEventVariantParam")]
public class GameEventVariantParam : BaseGameEvent
{
	private List<GameEventVariantParamListener> listeners = new List<GameEventVariantParamListener>();
	public void Raise(object value)
	{
		Debug.Log($"EVENT: {name}");
		for (int i = 0; i < listeners.Count; i++)
		{
			listeners[i].OnEventRaised(value);
		}
	}

	public void RegisterListener(GameEventVariantParamListener listener)
	{
		listeners.Add(listener);
	}

	public void UnregisterListener(GameEventVariantParamListener listener)
	{
		listeners.Remove(listener);
	}
}
