using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RopeContructor : MonoBehaviour
{
    public Transform StartTransform;
    public float RopeThickness = 0.1f;

    public void CreateRope()
    {
        if (!StartTransform)
        {
            Debug.Log("Start transform was not specified");
            return;
        }
        void CreateForTransform(Transform first, Transform next)
        {
            var rb = first.GetComponent<Rigidbody>();
            if (!rb)
                rb = first.AddComponent<Rigidbody>();
            rb.mass = 0.1f;
            var col = first.GetComponent<CapsuleCollider>();
            if (!col)
                col = first.AddComponent<CapsuleCollider>();
            col.radius = RopeThickness;
            col.height = Vector3.Distance(first.transform.position, next.transform.position);
            col.center = first.position - next.position;
            var joint = first.GetComponent<CharacterJoint>();
            if (!joint)
                joint = first.AddComponent<CharacterJoint>();
            if (first.parent != null)
            {
                var parBody = transform.parent.GetComponent<Rigidbody>();
                joint.connectedBody = parBody;
            }
        }
        Transform cur = StartTransform;
        Transform next = cur.GetChild(0);
        while (cur && next)
        {
            CreateForTransform(cur, next);
            cur = next;
            if (cur.childCount > 0)
                next = cur.GetChild(0);
            else
                next = null;
        }
    }
}
