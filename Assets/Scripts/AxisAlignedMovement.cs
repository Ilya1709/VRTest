using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AxisAlignedMovement : MonoBehaviour
{
    [SerializeField]
    Vector3 MovementAxis;
    [SerializeField]
    float MovementSpeed;
    bool isMoving;
    bool isReverse;

    public UnityEvent OnMovementStarted;
    public UnityEvent OnReverseStarted;
    public UnityEvent OnMovementStoped;

    public void StartMovement()
    {
        isReverse = false;
        DoStartMovement();
        OnMovementStarted?.Invoke();
    }

    public void StopMovement()
    {
        isMoving = false;
        OnMovementStoped?.Invoke();
    }

    public void StartReverseMovement()
    {
        isReverse = true;
        DoStartMovement();
        OnReverseStarted?.Invoke();
    }

    void DoStartMovement()
    {
        isMoving = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (isMoving)
        {
            transform.position += (isReverse ? -1 : 1) * MovementAxis.normalized * MovementSpeed * Time.deltaTime;
        }
    }
}
