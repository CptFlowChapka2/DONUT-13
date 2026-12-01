using System;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] private float maxAngleToBeGround=80;
    [SerializeField] private float maxAngleToBeWall=80;
    private void OnCollisionEnter(Collision collision)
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
    }

    private void OnCollisionExit(Collision collision)
    {
        if (Vector3.Angle(collision.GetContact(0).normal, Vector3.up) <= maxAngleToBeGround)
        {
            Player.instance.cumulState.isGrounded = false;
        }
        else if (Vector3.Angle(collision.GetContact(0).normal, Vector3.right ) <= maxAngleToBeGround 
                 ||Vector3.Angle(collision.GetContact(0).normal, Vector3.left ) <= maxAngleToBeGround )
        {
            Player.instance.cumulState.isOnWall = false; 
        }
    }
}
