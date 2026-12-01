using UnityEngine;

public class Idle : PlayerState
{
    [SerializeField] private float walkingSpeed = 10f;
    
    public override void OnEnter()
    {
        
    }

    public override void OnExit()
    {
        
    }

    public override void OnUpdate()
    {
        player.currentDirection = new Vector3(player.orientation, 0, 0).normalized;
        player.currentSpeed = walkingSpeed;
    }
}
