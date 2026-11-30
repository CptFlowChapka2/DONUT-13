using System;
using UnityEngine;

public abstract class ActionState : State
{
    [SerializeField] public ActionStateDurations durations;
    [NonSerialized] public int currentCount = 0;
}

[Serializable]
public struct ActionStateDurations
{
    public int anticipation;
    public int execution;
    public int recovery;

    public int TotalTime()
    {
        return anticipation + execution + recovery;
    }
}