using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class AlmightyButton : MonoBehaviour
{
    #region Singleton

    public static AlmightyButton instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion

    private Player player;

    [SerializeField] [SerializedDictionary]
    public SerializedDictionary<PlayerState, SerializedDictionary<FrameState, ActionState>>
        actionsToPerformDependingOnPlayerState =
            new SerializedDictionary<PlayerState, SerializedDictionary<FrameState, ActionState>>();

    private void Start()
    {
        player = Player.instance;
    }

    public void OnClick()
    {
        player.cumulState.currentAction =
            actionsToPerformDependingOnPlayerState[player.playerState][player.playerState.ReadFrameState()];
        StateMachine.instance.CheckForChange();
    }
}