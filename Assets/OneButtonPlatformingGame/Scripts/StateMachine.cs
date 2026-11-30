using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.Events;

public class StateMachine : MonoBehaviour
{
    #region Singleton

    public static StateMachine Instance;

    private void Awake()
    {
        Instance = this;
        onInterrupt.AddListener(OnInterrupt);
    }

    #endregion
    
    [SerializedDictionary(keyName:"CumulState", valueName:"ActionStateToReach")]
    [SerializeField] private SerializedDictionary<CumulState, ActionState> statesToReachDependingOnCurrentStates =
        new SerializedDictionary<CumulState, ActionState>();

    [SerializeField] private ActionState idleState;

    public UnityEvent<InterruptType> onInterrupt = new UnityEvent<InterruptType>();
    
    public void ObserveAndUpdate()
    {
        ref ActionState actionState = ref Player.Instance.currentActionState;
        if (actionState.currentCount >= actionState.durations.TotalTime())
        {
            actionState.OnExit();
            actionState = idleState;
            actionState.OnEnter();
        }
    }

    public void OnInterrupt(InterruptType iT)
    {
        Debug.Log("Interrupt");
        switch (iT)
        {
            case InterruptType.TheButton:
                ButtonInterrupt();
                break;
            case InterruptType.Natural:
                NaturalInterrupt();
                break;
            default:
                break;
        }
    }

    private void ButtonInterrupt()
    {
        var stateToReach = statesToReachDependingOnCurrentStates.ToList()
            .First(x => x.Key.Equals(new CumulState(Player.Instance.states.ToList())));
        if (stateToReach.Value == null) throw new KeyNotFoundException();
        ref ActionState actionState = ref Player.Instance.currentActionState;
        actionState.OnExit();
        actionState = stateToReach.Value;
        actionState.OnEnter();
    }

    private void NaturalInterrupt()
    {
        
    }
}

[Serializable]
public struct CumulState : IEquatable<CumulState>
{
    [SerializeField] public List<State> states;
    public bool Equals(CumulState other)
    {
        foreach (var s in states)
        {
            if (!other.states.Contains(s)) return false;
        }
        return true;
    }

    public CumulState(List<State> states)
    {
        this.states = states;
    }
}

public enum InterruptType
{
    None,
    TheButton,
    Natural
}
