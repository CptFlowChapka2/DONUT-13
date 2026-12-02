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

[Serializable]
public struct StateTimers
{
    public int anticipation;
    public int execution;
    public int recovery;

    public int TotalTime()
    {
        return anticipation + execution + recovery;
    }
}
