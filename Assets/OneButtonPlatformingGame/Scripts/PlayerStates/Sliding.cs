public class Sliding : PlayerState
{
    public override void OnEnter()
    {
        base.OnEnter();
        player.cumulState.currentAction = ActionState.Slide;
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
