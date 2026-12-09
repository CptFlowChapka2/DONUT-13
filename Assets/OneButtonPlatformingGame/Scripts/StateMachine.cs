using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    #region Singleton

    public static StateMachine instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion
    
    [SerializeField] private Dictionary<CumulState, PlayerState> allStates = new Dictionary<CumulState, PlayerState>();
    private Player player;
    private CumulState currentCumulState = new CumulState();
    
    private int t;

    private void Start()
    {
        player = Player.instance;
    }

    private void Update()
    {
        
    }

    private void ActionTimer()
    {
        if (player.cumulState.currentAction == ActionState.None) return;
        t += 1;
        if (t >= player.playerState.stateTimeFrame.TotalTime())
        {
            player.cumulState.currentAction = ActionState.None;
        }
    }

    private void FixedUpdate()
    {
        ActionTimer();   
        player.playerState.OnUpdate();
        player.ApplyVelocityChange();
        if (!player.cumulState.Equals(currentCumulState))//detection de changement de context 
        {
            if ( allStates[player.cumulState] is not null
                 &&player.playerState != allStates[player.cumulState])//Si l'action actuel est la même que l'action visé acune changement est opéré
            {
                ChangePlayerStateTo(allStates[player.cumulState]);
            }
            currentCumulState = player.cumulState;
        }
    }

    public void ChangePlayerStateTo(PlayerState state)
    {
        player.playerState.OnExit();
        player.playerState = state;
        t = 0;
        player.playerState.OnEnter();
    }
}
