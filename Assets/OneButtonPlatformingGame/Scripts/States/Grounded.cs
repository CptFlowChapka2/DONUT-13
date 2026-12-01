using UnityEngine;

public class Grounded : State
{
    public override void OnEnter()
    {
        player.states.Add(this);
    }

    public override Vector2 Tick()
    {
        return Vector2.zero;
    }

    public override void OnExit()
    {
        player.states.Remove(this);
    }
}
