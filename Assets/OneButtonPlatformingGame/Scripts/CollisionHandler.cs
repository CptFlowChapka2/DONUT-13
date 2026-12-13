using System;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    #region Singleton

    public static CollisionHandler instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion
    [SerializeField] private float maxAngleToBeGround=45;
    [SerializeField] private float maxAngleToBeWall=45;
    [NonSerialized] public float lastDepenetrationSpeed;
    private void OnCollisionStay(Collision collision)
    {
        CheckForSuitableCollisition(collision);
    }

    private void CheckForSuitableCollisition(Collision collision)
    {
        if (Vector3.Angle(collision.GetContact(0).normal, Vector3.up) <= maxAngleToBeGround)
        {
            Player.instance.cumulState.isGrounded = true;
        }
        else if (Vector3.Angle(collision.GetContact(0).normal, Vector3.right ) <= maxAngleToBeGround 
                 ||Vector3.Angle(collision.GetContact(0).normal, Vector3.left ) <= maxAngleToBeGround )
        {
            Player.instance.cumulState.isOnWall = true; 
        }
        StateMachine.instance.CheckForChange();
    }

    private void OnCollisionEnter(Collision collision)
    {
        CheckForSuitableCollisition(collision);
        lastDepenetrationSpeed = collision.impulse.magnitude / Time.fixedDeltaTime;
    }

    private void OnCollisionExit(Collision collision)
    {
        Player.instance.cumulState.isGrounded = false;
        Player.instance.cumulState.isOnWall = false; 
        StateMachine.instance.CheckForChange();
    }
}
