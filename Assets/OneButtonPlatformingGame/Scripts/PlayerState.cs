using System;
using TMPro;
using UnityEditor.VersionControl;
using UnityEngine;

public abstract class PlayerState : MonoBehaviour
{
    [SerializeField] public PlayerStateData stateDatas;

    protected Player player;
    [SerializeField]private Material debugmat;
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
        debugmat.color = stateDatas.debugColor;
        if(!player.debugVisual)player.meshFilter.mesh=stateDatas.debugAnticipationMesh;
        orientationWhenEnteringState = player.rightOriented;
        incidenceVector = player.rb.linearVelocity;
        relativity = (stateDatas.xSpeedIsRelative, stateDatas.ySpeedIsRelative);
        spawnDebugStateOnScene();
    }

    private void spawnDebugStateOnScene()
    {
        if (player.showDebugOnScene)
        {
            Debug.Log($"action{player.cumulState.currentAction}\ngrounded{player.cumulState.isGrounded}\nonWall{player.cumulState.isOnWall}");
            //TextMeshPro debugText = Instantiate(player.onSceneDebugText, player.transform.position + new Vector3(0, 0, -1f), transform.rotation);
            //debugText.text = name;
        }
    }

    public virtual void OnUpdate()
    {
        if(!player.debugVisual)
        {
            player.meshFilter.mesh = ReadFrameState() switch
            {
                FrameState.Anticipation => stateDatas.debugAnticipationMesh,
                FrameState.Exectution => stateDatas.debugExecutionMesh,
                FrameState.Relachement => stateDatas.debugRelachementMesh,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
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
    }

    public virtual FrameState ReadFrameState()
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


