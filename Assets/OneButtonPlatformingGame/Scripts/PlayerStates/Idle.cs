using UnityEngine;

public class Idle : PlayerState
{
    [SerializeField] private float idleSpeed = 10f;
    
    public override void OnEnter()
    {
        
    }

    public override void OnExit()
    {
        
    }

    public override void OnUpdate()
    {
        player.rb.linearVelocity = new Vector3(idleSpeed * player.orientation, 0, 0);
    }
}
