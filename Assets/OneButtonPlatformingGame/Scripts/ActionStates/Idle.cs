using UnityEngine;

public class Idle : ActionState
{
    public override void OnEnter()
    {
        Player.Instance.currentActionState = this;
        Player.Instance.states.Add(this);
    }

    public override Vector2 Tick()
    {
        currentCount++;
        return Vector2.zero;
    }

    public override void OnExit()
    {
        currentCount = 0;
        Player.Instance.states.Remove(this);
    }
}
