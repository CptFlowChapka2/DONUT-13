using UnityEngine;

public class Uppercut : ActionState
{
    public override void OnEnter()
    {
        Player.Instance.currentActionState = this;
        Player.Instance.states.Add(this);
    }

    public override Vector2 Tick()
    {
        currentCount++;
        return Vector2.up * (20 * Time.fixedDeltaTime);
    }

    public override void OnExit()
    {
        currentCount = 0;
        Player.Instance.states.Remove(this);
    }
}
