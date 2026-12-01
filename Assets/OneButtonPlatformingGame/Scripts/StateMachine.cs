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
    
    private float t;

    private void Start()
    {
        player = Player.instance;
    }

    private void Update()
    {
        ActionTimer();

        //Check un potentiel changement de cumulState pour ajuster le PlayerState
        if (!player.cumulState.Equals(currentCumulState))
        {
            if (player.playerState != allStates[player.cumulState])
            {
                ChangePlayerStateTo(allStates[player.cumulState]);
            }
            currentCumulState = player.cumulState;
        }
    }

    private void ActionTimer()
    {
        if (player.cumulState.currentAction == ActionState.None) return;
        t += Time.deltaTime;
        if (t >= player.playerState.stateTimeFrame.TotalTime())
        {
            player.cumulState.currentAction = ActionState.None;
        }
    }

    private void FixedUpdate()
    {
        player.playerState.OnUpdate();
        player.ApplyVelocityChange();
    }

    public void ChangePlayerStateTo(PlayerState state)
    {
        player.playerState.OnExit();
        player.playerState = state;
        t = 0;
        player.playerState.OnEnter();
    }
}
