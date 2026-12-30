using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class WallJumping : PlayerState
{
    [SerializeField] public Dictionary<int, PlayerStateData> PossibleStateDatas;

    public override void OnEnter()
    {
        
        
        base.OnEnter();
        CollisionHandler.instance.ReverifyCumulState(out var hits);
        StateMachine.instance.CheckForChange();

        (int left, int right) answer=(0,0);
        foreach (var valueTuple in hits[1])
        {
            if (valueTuple.hasValue) answer.left++;
        }
        foreach (var valueTuple in hits[2])
        {
            if (valueTuple.hasValue) answer.right++;
        }
        Debug.Log(answer.right-answer.left);
        orientationWhenEnteringState = (answer.right-answer.left) switch
        {
            0=>-orientationWhenEnteringState,
            >=1=>-1,
            <=-1=>1
        } ;
        player.rightOriented =orientationWhenEnteringState ;
        player.meshRenderer.gameObject.transform.forward = player.rightOriented switch
        {
            >=1 => Vector3.right,
            <=-1 => Vector3.left
        };
        player.cumulState.currentAction = ActionState.WallJump;
        first = true;
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    private bool first = true;

    public override void OnUpdate()
    {
        if (ReadFrameState() == FrameState.Exectution && first)
        {
            first = false;
            int entrance = player.inputDir;
            if (player.inputDir != 0 && player.inputDir == (int)Mathf.Sign(incidenceVector.x))
            {
                entrance = 1;
            }
            else if (player.inputDir != 0)
            {
                entrance = -1;
            }

            stateDatas = PossibleStateDatas[entrance];
            Debug.Log(orientationWhenEnteringState+" "+stateDatas.name);
        }

        base.OnUpdate();
    }
}
    