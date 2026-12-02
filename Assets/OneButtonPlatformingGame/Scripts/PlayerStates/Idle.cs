using System;
using UnityEngine;

public class Idle : PlayerState
{
    [SerializeField] private float walkingSpeed = 10f;

    private void Awake()
    {
        stateTimeFrame.execution = Int32.MaxValue;
    }

    public override void OnEnter()
    {
        player.meshRenderer.material.color = stateColor;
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
