using System;
using UnityEngine;

public class Idle : PlayerState
{
    [SerializeField] private float walkingSpeed = 10f;

    private void Awake()
    {
        stateDatas.framesDatas.execution = Int32.MaxValue;
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }

    public override void OnExit()
    {
        
    }

    public override void OnUpdate()
    {
        player.currentMovementVector = new Vector3(player.orientation * walkingSpeed, 0, 0);
    }
}
