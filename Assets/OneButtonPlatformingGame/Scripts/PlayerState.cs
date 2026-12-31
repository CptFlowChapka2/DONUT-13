using System;
using TMPro;
using UnityEditor.VersionControl;
using UnityEngine;

public abstract class PlayerState : MonoBehaviour
{
    [SerializeField] public PlayerStateData stateDatas;

    #region UniversalDrift

    [SerializeField] public bool canDrift;
    [SerializeField] public bool canSwitchDirectionAtEnter=false;

    [Serializable]
    public struct DriftValue
    {
        [SerializeField] public float airAccel;
        [SerializeField] public float speedLimitBeforeNotAdding;
        [Range(0, 1)] [SerializeField] public float weightBrutality;
    }

    [SerializeField] protected DriftValue drift;

    #endregion


    protected Player player;

    protected int orientationWhenEnteringState = 0;
    protected Vector3 incidenceVector;
    protected float xSpeed = 0;
    protected float ySpeed = 0;
    protected (bool x, bool y) relativity;

    #region visual stuff

    public (
        AnimationClip anticipation,
        AnimationClip execution,
        AnimationClip relachement) animations;

    [SerializeField] private Material debugmat;

    #endregion

    private void Start()
    {
        player = Player.instance;
    }

    public virtual void OnEnter()
    {
        debugmat.color = stateDatas.debugColor;
        if (!player.debugVisual) player.meshFilter.mesh = stateDatas.debugAnticipationMesh;
        orientationWhenEnteringState = player.rightOriented;
        incidenceVector = player.rb.linearVelocity;
        relativity = (stateDatas.xSpeedIsRelative, stateDatas.ySpeedIsRelative);
        if (canSwitchDirectionAtEnter)
        {
            player.VerifyOrientation();
            orientationWhenEnteringState = player.inputDir==0 ?orientationWhenEnteringState :player.inputDir;
        }
        //only if debug
        spawnDebugStateOnScene();
    }

    private void spawnDebugStateOnScene()
    {
        if (player.showDebugOnScene)
        {
            Debug.Log(
                $"action{player.cumulState.currentAction}\ngrounded{player.cumulState.isGrounded}\nonWall{player.cumulState.isOnWall}");
            //TextMeshPro debugText = Instantiate(player.onSceneDebugText, player.transform.position + new Vector3(0, 0, -1f), transform.rotation);
            //debugText.text = name;
        }
    }

    public virtual void OnUpdate()
    {
        //visuel
        if (!player.debugVisual)
        {
            player.meshFilter.mesh = ReadFrameState() switch
            {
                FrameState.Anticipation => stateDatas.debugAnticipationMesh,
                FrameState.Exectution => stateDatas.debugExecutionMesh,
                FrameState.Relachement => stateDatas.debugRelachementMesh,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        //

        float txSpeed = xSpeed;
        float tySpeed = ySpeed;

        if (relativity.x) txSpeed = incidenceVector.x;
        if (relativity.y) tySpeed = incidenceVector.y;

        player.currentMovementVector = new Vector3(
            (Mathf.Abs(txSpeed) + stateDatas.xSpeedEachFrame[StateMachine.instance.t - 1]) *
            orientationWhenEnteringState,
            (Mathf.Abs(tySpeed) + stateDatas.ySpeedEachFrame[StateMachine.instance.t - 1]),
            0);
        if (canDrift) player.currentMovementVector.x = Drift();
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

        if (StateMachine.instance.t <= stateDatas.framesDatas.execution)
        {
            return FrameState.Exectution;
        }

        return FrameState.Relachement;
    }

    public virtual float Drift()
    {
        float outpout = player.currentMovementVector.x;
        //gestion en x
        if (player.inputDir == 0) return outpout;
        
        //cas dans le même sens
        if ((outpout==0||Math.Sign(player.inputDir) == Math.Sign(outpout) )&&
            Mathf.Abs(outpout) < drift.speedLimitBeforeNotAdding)
        {
            
            outpout = Mathf.MoveTowards(
                outpout,
                player.inputDir * drift.speedLimitBeforeNotAdding,
                drift.airAccel * Time.fixedDeltaTime
            );
        }
        //cas dans le sens inverse
        else if ((int)Mathf.Sign(player.inputDir) != (int)Mathf.Sign(outpout))
        {
            //absolute oeuvre d'art
            float weight =
                Mathf.Clamp(
                    -(Mathf.Abs((drift.speedLimitBeforeNotAdding * player.inputDir) * Time.fixedDeltaTime -
                                outpout)) * drift.weightBrutality + 2, 1, Mathf.Infinity);
            outpout += drift.airAccel * weight * player.inputDir * Time.fixedDeltaTime;
        }

        return outpout;
    }
}

[Serializable]
public enum FrameState
{
    Anticipation,
    Exectution,
    Relachement
}