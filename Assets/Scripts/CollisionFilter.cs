using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CollisionFilter : MonoBehaviour
{
    [SerializeField]
    GameObject[] AllowedGameObjects;
    [SerializeField]
    string[] AllowedTags;
    public GameObjectEvent OnObjectFiltered;
    public void FilterGameObject(GameObject go)
    {
        bool filtered = false;
        if (AllowedGameObjects != null && AllowedGameObjects.Length > 0)
            if (AllowedGameObjects.Contains(go))
                filtered = true;
        if (!filtered && AllowedTags != null && AllowedTags.Length > 0)
            if (AllowedTags.Contains(go.tag))
                filtered = true;
        if (filtered)
            OnObjectFiltered.Invoke(go);
    }
}
