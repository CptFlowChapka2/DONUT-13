using System;
using UnityEngine;

public class Diving : PlayerState
{
    [SerializeField] private float speed; 
    [SerializeField] private float angle; 
    private Vector3 inDir;
    public override void OnEnter()
    {
        inDir = player.currentDirection;
        player.meshRenderer.material.color = stateColor;

        Vector3 dir = player.orientation switch {
            1=>Vector3.right,
            -1=>Vector3.left,
            0=>Vector3.right*Mathf.Sign(inDir.x),
            _ => throw new ArgumentOutOfRangeException()
        };
        dir = (Quaternion.AngleAxis(angle * player.orientation, Vector3.forward) * dir).normalized;

        player.currentDirection = dir;

        player.currentSpeed = (Mathf.Approximately(player.orientation, Mathf.Sign(inDir.x))) switch {
            true => Mathf.Max(speed,inDir.x),
            false => speed
        };
        


    }

    public override void OnExit()
    {
        
        
    }

    public override void OnUpdate()
    {
        
        
        
    }
}
