using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Sliding : PlayerState
{
    [SerializeField] private float playerHeightWhileSliding = 2;
    
    [SerializeField] private float absoluteValueForStopping = 0;
    [SerializeField] private int nbrOfAnticipationFrame = 3;
    [SerializeField] private int nbrOfRelachementFrame = 3;
    [SerializeField] private List<SlideTresholds> SlideTresholdsList = new List<SlideTresholds>();

    private int t;
    
    
    public override void OnEnter()
    {
        base.OnEnter();
        t = 0;
        player.cumulState.currentAction = ActionState.Slide;
        player.currentMovementVector = 
            new Vector3(incidenceVector.x+ 
                        ((Mathf.Abs(incidenceVector.y))*Mathf.Sign(incidenceVector.x))
                , 0, 0);
        player.boxCollider.size = new Vector3(1,playerHeightWhileSliding,1);
        player.boxCollider.center = new Vector3(0, playerHeightWhileSliding/2, 0);
        player.bufferGrounded = true;
        player.cumulState.isGrounded=true;

        player.meshRenderer.gameObject.transform.localScale = new Vector3(
            player.meshRenderer.gameObject.transform.localScale.x,
            playerHeightWhileSliding / 2,
            player.meshRenderer.gameObject.transform.localScale.z);
        player.meshRenderer.gameObject.transform.localPosition = new Vector3(0, 1-playerHeightWhileSliding/2, 0);
    }

    public override void OnExit()
    {
        base.OnExit();
        if (Physics.Raycast(player.transform.position, Vector3.up, out var hit,player.yColiderHeight.y)&&!hit.transform.gameObject.CompareTag(Player.PlayerTag))
        {
            Debug.DrawLine(player.transform.position,player.transform.position+ Vector3.up* player.yColiderHeight.y,Color.darkRed,50);
            player.KillPlayer();
        }
        Player.instance.boxCollider.size = Player.instance.yColiderHeight;
        player.meshRenderer.gameObject.transform.localScale = Vector3.one;
        Player.instance.boxCollider.center = Player.instance.yColiderCenter;
        player.meshRenderer.gameObject.transform.localPosition = new Vector3(0,1,0);
        
    }

    public override FrameState ReadFrameState()
    {
        if((int)Mathf.Sign(t)==-1)
        {
            return FrameState.Relachement;
        }
        if (t<= nbrOfAnticipationFrame)
        {
            return FrameState.Anticipation;
        }
        return FrameState.Exectution;
    }

    public override void OnUpdate()
    {
        t++;
        if(t==2)Player.instance.bufferGrounded = false;
        switch (ReadFrameState())
        {
            case FrameState.Anticipation:
                if (player.currentMovementVector.magnitude<=absoluteValueForStopping)
                {
                    t = -nbrOfRelachementFrame-1;
                    player.currentMovementVector = Vector3.zero;
                    break;
                }
                break;
            case FrameState.Exectution:
                if (player.currentMovementVector.magnitude<=absoluteValueForStopping)
                {
                    t = -nbrOfRelachementFrame-1;
                    player.currentMovementVector = Vector3.zero;
                    break;
                }
                player.currentMovementVector = new Vector3(player.currentMovementVector.x-(player.currentMovementVector.x*(CheckTresholdValue(t)/100)), 0, 0);
                break;
            case FrameState.Relachement:
                if(t==-1)
                {
                    player.cumulState.currentAction = ActionState.None;
                    StateMachine.instance.CheckForChange();
                }
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        if(!player.debugVisual)
        { player.meshFilter.mesh = ReadFrameState() switch
            {
                FrameState.Anticipation => stateDatas.debugAnticipationMesh,
                FrameState.Exectution => stateDatas.debugExecutionMesh,
                FrameState.Relachement => stateDatas.debugRelachementMesh,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }

    private float CheckTresholdValue(int t)
    {
        
        var val= SlideTresholdsList.FindAll(x => x.from <= t).OrderBy(x=>x.from).Last();
        if (player.inputDir == 0 ||
            (int)Mathf.Sign(Player.instance.inputDir) == (int)Mathf.Sign(player.currentMovementVector.x))
        {
            return val.percent;
        }
        else
        {
            return val.strongerPercent;
        }
    }
    [Serializable]private struct SlideTresholds
    {
        public int from;
        public float percent;
        public float strongerPercent;
    }
}
