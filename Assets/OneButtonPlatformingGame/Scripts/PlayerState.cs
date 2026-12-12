using System;
using UnityEngine;

public abstract class PlayerState : MonoBehaviour
{
    [SerializeField] public PlayerStateData stateDatas;

    protected Player player;
    protected int orientationWhenEnteringState = 0;
    protected Vector3 incidenceVector;
    protected float xSpeed = 0;
    protected float ySpeed = 0;
    protected (bool x , bool y) relativity;
    public (
        AnimationClip anticipation,
        AnimationClip execution, 
        AnimationClip relachement) animations;

    private void Start()
    {
        player = Player.instance;
    }

    public virtual void OnEnter()
    {
        player.meshRenderer.material.color = stateDatas.debugColor;
        orientationWhenEnteringState = player.rightOriented;
        incidenceVector = player.rb.linearVelocity;
        relativity = (stateDatas.xSpeedIsRelative, stateDatas.ySpeedIsRelative);
    }

    public virtual void OnUpdate()
    {
        float txSpeed = xSpeed;
        float tySpeed = ySpeed;
        
        if (relativity.x) txSpeed = incidenceVector.x;
        if (relativity.y) tySpeed = incidenceVector.y;
        
        player.currentMovementVector = new Vector3(
            (Mathf.Abs(txSpeed) + stateDatas.xSpeedEachFrame[StateMachine.instance.t - 1]) * orientationWhenEnteringState,
            (Mathf.Abs(tySpeed) + stateDatas.ySpeedEachFrame[StateMachine.instance.t - 1]),
            0);
    }

    public virtual void OnExit()
    {
        player.cumulState.currentAction = ActionState.None;
    }

    public FrameState ReadFrameState()
    {
        if (StateMachine.instance.t <= stateDatas.framesDatas.anticipation)
        {
            return FrameState.Anticipation;
        }
        if(StateMachine.instance.t<=stateDatas.framesDatas.execution)
        {
            return FrameState.Exectution;
        }
        return FrameState.Relachement;
    }
    
}
[Serializable]public enum FrameState
{
    Anticipation,
    Exectution,
    Relachement
}


