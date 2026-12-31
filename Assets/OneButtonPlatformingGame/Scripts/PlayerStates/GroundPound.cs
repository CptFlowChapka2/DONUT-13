using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class GroundPound : PlayerState
{
    [SerializeField] private int nbrOfAnticipationFrame = 3;
    [SerializeField] private List<GroundPoundTresholds> tresholds = new List<GroundPoundTresholds>();
    [SerializeField] private float distanceForSuperJump=5;
    

    private int t;
    private Vector3 posAtEntry;
    
    public override void OnEnter()
    {
        base.OnEnter();
        t = 0;
        posAtEntry = player.transform.position;

    }

    public override void OnExit()
    {
       base.OnExit();
       
    }

    public override void OnUpdate()
    {
        t++;
        switch (ReadFrameState())
        {
            case FrameState.Anticipation:
                player.currentMovementVector = Vector3.zero;
                break;
            case FrameState.Exectution:
                player.currentMovementVector = Vector3.down * CheckTresholdValue(t);
                if (Vector3.Distance(posAtEntry, player.transform.position) > distanceForSuperJump)
                    player.cumulState.currentAction = ActionState.SuperGroundPound;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }


    }
    private float CheckTresholdValue(int ti)
    {
        
        var val= tresholds.FindAll(x => x.from <= ti).OrderBy(x=>x.from).Last();
        return val.speed;
    }

    public override FrameState ReadFrameState()
    {
        if (t<= nbrOfAnticipationFrame)
        {
            return FrameState.Anticipation;
        }
        return FrameState.Exectution;
    }
    [Serializable]private struct GroundPoundTresholds
    {
        public int from;
        public float speed;
    }
    
}

