using UnityEngine;

public class Jumping : PlayerState
{
    public override void OnEnter()
    {
       Debug.Log("UPPERCUT");
    }

    public override void OnExit()
    {
        Debug.Log("plus uppercut");
    }

    public override void OnUpdate()
    {
        Debug.Log("uppercuting");
    }
}
