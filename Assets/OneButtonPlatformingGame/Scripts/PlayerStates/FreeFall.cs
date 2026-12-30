using System;
using Unity.Mathematics;
using UnityEngine;

public class FreeFall : PlayerState
{
    [SerializeField] private float airAccel;
    [SerializeField] private float gravitySpeed;
    [SerializeField] private float speedLimitBeforeNotAdding;
    [Range(0, 1)] [SerializeField] private float weightBrutality;

    private Vector3 movementWhenEnteringState;
    private float yPositionWhenEnteringState;

    private float t = 0;
    private float localXSpeed;
    private float localYSpeed;

    private void Awake()
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        
        movementWhenEnteringState = player.rb.linearVelocity;
        yPositionWhenEnteringState = player.transform.position.y;
        
        localXSpeed = movementWhenEnteringState.x;
        localYSpeed = movementWhenEnteringState.y;

        player.cumulState.currentAction = ActionState.None;
        StateMachine.instance.CheckForChange();
        t = 0;
    }

    public override void OnExit()
    {
       base.OnExit();
       
    }

    public override void OnUpdate()
    {
        
        t += Time.fixedDeltaTime;
        localYSpeed = movementWhenEnteringState.y - gravitySpeed * t;
        
        
        Vector3 velocity = new Vector3(Drift(), localYSpeed, 0f);
        player.currentMovementVector = velocity;
    }
    
    
}