using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MesureDistanceToObjects : MonoBehaviour
{
    [SerializeField]
    Transform MesureFromObject;
    [SerializeField]
    Transform[] ObjectsList;
    float lastDist = -1f;

    public FloatEvent OnMinimumDistanceChanged;


    private void Update()
    {
        if (!MesureFromObject)
            return;
        var minDistance = Mathf.Infinity;
        foreach (Transform t in ObjectsList)
        {
            var dist = Vector3.Distance(t.position, MesureFromObject.position);
            if (dist < minDistance)             
                minDistance = dist;            
        }        
        if (lastDist != minDistance)
            OnMinimumDistanceChanged.Invoke(minDistance);
    }
}
