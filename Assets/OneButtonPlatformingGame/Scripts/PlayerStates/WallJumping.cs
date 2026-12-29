using System;
using System.Collections.Generic;
using UnityEngine;

public class WallJumping : PlayerState
{
    [SerializeField] public Dictionary<int, PlayerStateData> PossibleStateDatas;

    public override void OnEnter()
    {
        
        
        base.OnEnter();
        player.rightOriented = -player.rightOriented;
        player.meshRenderer.gameObject.transform.forward = player.rightOriented switch
        {
            1 => Vector3.right,
            -1 => Vector3.left
        };
        orientationWhenEnteringState = -orientationWhenEnteringState;
        Debug.Log(orientationWhenEnteringState);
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
            Debug.Log(player.inputDir+" "+stateDatas.name);
        }

        base.OnUpdate();
    }
}
    