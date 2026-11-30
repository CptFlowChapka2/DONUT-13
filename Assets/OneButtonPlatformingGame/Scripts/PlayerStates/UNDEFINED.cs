public class UNDEFINED : PlayerState
{
    public override void OnEnter()
    {
        player.cumulState.currentAction = ActionState.None;
    }

    public override void OnExit()
    {
        
    }

    public override void OnUpdate()
    {
        
    }
}
