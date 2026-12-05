using System;
using UnityEngine;

public abstract class PlayerState : MonoBehaviour
{
    [SerializeField] public StateTimers stateTimeFrame;
    [SerializeField] protected Color stateColor;

    protected Player player;

    private void Start()
    {
        player = Player.instance;
    }

    public virtual void OnEnter() { }
    public virtual void OnUpdate() { }
    public virtual void OnExit() { }
}


