using System;
using UnityEngine;

public abstract class PlayerState : MonoBehaviour
{
    [SerializeField] public PlayerStateData stateDatas;

    protected Player player;
    protected int orientationWhenEnteringState = 0;
    protected Vector3 incidenceVector;

    private void Start()
    {
        player = Player.instance;
    }

    public virtual void OnEnter()
    {
        player.meshRenderer.material.color = stateDatas.debugColor;
        orientationWhenEnteringState = player.orientation;
        incidenceVector = player.rb.linearVelocity;
    }

    public virtual void OnUpdate()
    {
        float xSpeed = 0;
        float ySpeed = 0;
        
        if (stateDatas.xSpeedIsRelative) xSpeed = incidenceVector.x;
        if (stateDatas.ySpeedIsRelative) ySpeed = incidenceVector.y;
        
        player.currentMovementVector = new Vector3(
            (Mathf.Abs(xSpeed) + stateDatas.xSpeedEachFrame[StateMachine.instance.t - 1]) * orientationWhenEnteringState,
            (Mathf.Abs(ySpeed) + stateDatas.ySpeedEachFrame[StateMachine.instance.t - 1]),
            0);
    }
    public virtual void OnExit() { }
}


