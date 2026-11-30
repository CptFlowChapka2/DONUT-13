using System;
using System.Linq;
using UnityEngine;

public class Idle : ActionState
{
    [SerializeField] private float speed;
    [SerializeField] private float airSpeed;
    public override void OnEnter()
    {
        Player.Instance.currentActionState = this;
        Player.Instance.states.Add(this);
    }

    public override Vector2 Tick()
    {
        currentCount++;
        Vector2 outpout = Player.Instance.orientation switch {
            1f=> new Vector2(1,0),
            -1f=> new Vector2(-1,0),
            _ => Vector2.zero
        };

        float f = Player.Instance.states.Any(x => x is Grounded) switch
        {
            true => speed,
            false => airSpeed
        };
        return outpout*(f*Time.fixedDeltaTime);
    }

    public override void OnExit()
    {
        currentCount = 0;
        Player.Instance.states.Remove(this);
    }
}
