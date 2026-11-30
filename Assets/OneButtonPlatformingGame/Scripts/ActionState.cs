using UnityEngine;

public abstract class ActionState : State
{
    [SerializeField] protected ActionStateDurations durations;
}

public struct ActionStateDurations
{
    public float anticipation;
    public float execution;
    public float recovery;
}