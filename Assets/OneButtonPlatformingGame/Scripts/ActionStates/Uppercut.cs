using UnityEngine;

public class Uppercut : ActionState
{
    [SerializeField] private float upSpeed = 20;
    
    public override void OnEnter()
    {
        Player.Instance.currentActionState = this;
        Player.Instance.states.Add(this);
    }

    public override Vector2 Tick()
    {
        currentCount++;
        return Vector2.up * (upSpeed * Time.fixedDeltaTime);
    }

    public override void OnExit()
    {
        currentCount = 0;
        Player.Instance.states.Remove(this);
    }
}
