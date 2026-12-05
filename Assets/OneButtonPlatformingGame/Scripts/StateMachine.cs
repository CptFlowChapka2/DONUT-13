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
        
    }

    private void ActionTimer()
    {
        if (player.cumulState.currentAction == ActionState.None) return;
        t += 1;
        if (t >= player.playerState.stateDatas.framesDatas.TotalTime())
        {
            player.cumulState.currentAction = ActionState.None;
        }
    }

    private void FixedUpdate()
    {
        ActionTimer();   
        player.playerState.OnUpdate();
        player.ApplyVelocityChange();
        if (!player.cumulState.Equals(currentCumulState))
        {
            if (player.playerState != allStates[player.cumulState])
            {
                ChangePlayerStateTo(allStates[player.cumulState]);
            }
            currentCumulState = player.cumulState;
        }
    }

    public void ChangePlayerStateTo(PlayerState state)
    {
        //if(state is null)return;
        player.playerState.OnExit();
        player.playerState = state;
        t = 0;
        player.playerState.OnEnter();
    }
}
