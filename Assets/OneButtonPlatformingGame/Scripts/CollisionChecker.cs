using System;
using UnityEngine;

public class CollisionChecker : MonoBehaviour
{
    [Header("Angle Values")]
    [SerializeField] private float groundAngle;
    
    [Header("States To Apply")]
    [SerializeField] private State groundedState;

    private void OnCollisionEnter(Collision other)
    {
        Vector3 direction = other.contacts[0].normal;
        float angle = Vector3.Angle(Vector3.up, direction);
        if (angle < groundAngle)
        {
            groundedState.OnEnter();
        }
    }
    
    private void OnCollisionExit(Collision other)
    {
        groundedState.OnExit();
    }
}
