using System;
using UnityEngine;

public class Idle : PlayerState
{
    [SerializeField] private float walkingSpeed = 10f;

    private void Awake()
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        player.cumulState.currentAction = ActionState.None;
        StateMachine.instance.CheckForChange();
    }

    public override void OnExit()
    {
       base.OnExit();
        
    }

    public override void OnUpdate()
    {
        player.currentMovementVector = new Vector3(player.inputDir * walkingSpeed, 0, 0);
    }
}
