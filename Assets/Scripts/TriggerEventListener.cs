using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerEventListener : MonoBehaviour
{
    public GameObjectEvent OnTriggerEntered;
    public GameObjectEvent OnTriggerStayed;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Trigger enter on object {gameObject.name} collided with {other.gameObject}");
        OnTriggerEntered?.Invoke(other.gameObject);
    }

    private void OnTriggerStay(Collider other)
    {
        OnTriggerStayed?.Invoke(other.gameObject);    
    }
}
