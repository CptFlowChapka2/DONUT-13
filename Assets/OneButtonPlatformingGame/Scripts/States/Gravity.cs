using System;
using UnityEngine;

public class Gravity : State
{
    [SerializeField] private float gravityValue = -9.81f;

    public override void OnEnter()
    {
        player.states.Add(this);
    }

    public override Vector2 Tick()
    {
        return new Vector2(0f, gravityValue) * Time.fixedDeltaTime;
    }

    public override void OnExit()
    {
        player.states.Remove(this);
    }
}
