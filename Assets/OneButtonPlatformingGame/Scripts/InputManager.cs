using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private bool runnerMode = false;
    
    private Player player;
    private InputAction changeDirectionAction;
    private InputAction almightyButtonAction;
    private InputAction resetButtonAction;

    private void Start()
    {
        changeDirectionAction = InputSystem.actions["Move"];
        almightyButtonAction = InputSystem.actions["AlmightyButton"];
        resetButtonAction = InputSystem.actions["Reset"];
        player = Player.instance;
    }

    private void FixedUpdate()
    {
        if(player.playerDead)return;
        if (resetButtonAction.WasPerformedThisFrame())
        {
            Player.instance.ResetPosition();
        }
        if (runnerMode)
        {
            if (changeDirectionAction.WasPressedThisFrame())
            {
                player.inputDir = (int)changeDirectionAction.ReadValue<Vector2>().x;
            }
        }
        else
        {
            player.inputDir = (int)changeDirectionAction.ReadValue<Vector2>().x;
        }

        if (!almightyButtonAction.WasPressedThisFrame()) return;
        AlmightyButton.instance.OnClick();
    }
}
