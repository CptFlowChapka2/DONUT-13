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
        float o = player.orientation;
        
        switch (Player.Instance.states.Any(x => x is Grounded))
        {
            case false:
                Vector2 output = new Vector2(o, 0);
                return output * (airSpeed * Time.fixedDeltaTime);
                break;
            case true:
                Vector3 velocity = new Vector3 (o * speed, 0, 0);
                Player.Instance.SetOverride(velocity);
                return Vector2.zero;
                break;
        }
    }

    public override void OnExit()
    {
        currentCount = 0;
        Player.Instance.states.Remove(this);
    }
}
