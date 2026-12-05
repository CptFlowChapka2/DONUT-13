using UnityEngine;

public class Jumping : PlayerState
{
    [SerializeField] private float enterSpeed = 15;
    [SerializeField] private float speed = 10;
    
    public override void OnEnter()
    {
        player.meshRenderer.material.color = stateDatas.debugColor;
        player.cumulState.isGrounded = false;
        player.currentSpeed = enterSpeed;
        player.currentDirection = new Vector3(player.rb.linearVelocity.x,enterSpeed).normalized;
    }

    public override void OnExit()
    {
       
    }

    public override void OnUpdate()
    {
        player.currentSpeed = speed;
        player.currentDirection = new Vector3(player.rb.linearVelocity.x,speed).normalized;
    }
}
