using System;
using System.Linq;
using UnityEngine;

public class Gravity : State
{
    [SerializeField] private float gravityValue = -9.81f;
    [SerializeField] private float gravityValueOnGound = -9.81f/2;

    public override void OnEnter()
    {
        player.states.Add(this);
    }

    public override Vector2 Tick()
    {
        float speedMult = Player.Instance.states.Any(x => x is Grounded) switch
        {
            true => gravityValueOnGound,
            false => gravityValue
        };
        return new Vector2(0f, speedMult) * Time.fixedDeltaTime;
    }

    public override void OnExit()
    {
        player.states.Remove(this);
    }
}
