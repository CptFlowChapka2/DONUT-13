using System.Collections.Generic;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    #region Singleton

    public static StateMachine Instance;

    private void Awake()
    {
        Instance = this;
    }

    #endregion
    
    [SerializeField] private Dictionary<CumulState, ActionState> statesToReachDependingOnCurrentStates = new Dictionary<CumulState, ActionState>();
}
