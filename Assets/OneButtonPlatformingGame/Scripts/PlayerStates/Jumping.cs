using UnityEngine;

public class Jumping : PlayerState
{
    public override void OnEnter()
    {
        base.OnEnter();
        player.cumulState.isGrounded = false;
    }

    public override void OnExit()
    {
       base.OnExit();
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }
}
