using System;
using UnityEngine;

public class Diving : PlayerState
{
    [SerializeField] private float minimalSpeed;
    public override void OnEnter()
    {
        base.OnEnter();
        
    }

    public override void OnExit()
    {
       base.OnExit();
       player.rightOriented = orientationWhenEnteringState;

    }

    public override void OnUpdate()
    {
        switch (ReadFrameState())
        {
            case FrameState.Anticipation:
                relativity.x = false;
                xSpeed = 0;
                base.OnUpdate();
                break;
            case FrameState.Exectution:
                xSpeed = minimalSpeed;
                relativity.x = !((int)Mathf.Sign(incidenceVector.x)!=player.rightOriented
                                 ||Mathf.Abs(incidenceVector.x) < minimalSpeed);
                base.OnUpdate();
                break;
            case FrameState.Relachement:
                xSpeed = minimalSpeed;
                relativity.x = !((int)Mathf.Sign(incidenceVector.x)!=player.rightOriented
                                 ||Mathf.Abs(incidenceVector.x) < minimalSpeed);
                base.OnUpdate();
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        
    }
    
}
