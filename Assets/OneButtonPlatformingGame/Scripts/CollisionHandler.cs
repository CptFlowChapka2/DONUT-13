using System;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] private float maxAngleToBeGround=45;
    [SerializeField] private float maxAngleToBeWall=45;
    private void OnCollisionStay(Collision collision)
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
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Death"))
        {
            Player.instance.transform.position = Vector3.zero;
        }
        
        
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
        Player.instance.cumulState.isGrounded = false;
        Player.instance.cumulState.isOnWall = false; 
    }
}
