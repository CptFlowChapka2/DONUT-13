using System;
using UnityEngine;

public class Diving : PlayerState
{
    [SerializeField] private float speed; 
    [SerializeField] private float angle; 
    private Vector3 inDir;
    public override void OnEnter()
    {
        base.OnEnter();
    }

    public override void OnExit()
    {
        
        
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }
}
