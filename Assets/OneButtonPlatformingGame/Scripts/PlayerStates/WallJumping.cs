public class WallJumping : PlayerState
{
    public override void OnEnter()
    {
        base.OnEnter();
        player.cumulState.currentAction = ActionState.WallJump;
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
