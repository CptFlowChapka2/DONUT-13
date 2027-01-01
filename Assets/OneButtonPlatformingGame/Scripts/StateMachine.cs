using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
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

    [NonSerialized] public int t;

    private void Start()
    {
        player = Player.instance;
    }

    private void Update()
    {
        
    }

    private void ActionTimer()
    {
        if (player.cumulState.currentAction == ActionState.None || player.playerState.stateDatas.framesDatas.execution==-1) return;
        t += 1;
        if (t >= player.playerState.stateDatas.framesDatas.TotalTime())
        {
            player.cumulState.currentAction = ActionState.None;
        }
    }

    private void FixedUpdate()
    {
        CollisionHandler.instance.ReverifyCumulState(out var hit);
        CheckForChange();
        ActionTimer();
        player.playerState.OnUpdate();
        player.ApplyVelocityChange();
    }

    public void CheckForChange()
    {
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
