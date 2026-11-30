using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    #region Singleton

    public static InputReader Instance;

    private void Awake()
    {
        Instance = this;
    }

    #endregion

    [SerializeField] private bool runnerMode;

    [SerializeField] private Player player;
    private InputAction almightyButtonAction;
    private InputAction orientationAction;

    private void Start()
    {
        almightyButtonAction = InputSystem.actions.FindAction("AlmightyButton");
        orientationAction = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        if (runnerMode)
        {
            if (orientationAction.WasPressedThisFrame())
            {
                player.orientation = orientationAction.ReadValue<Vector2>().x;
            }
        }
        else
        {
            player.orientation = orientationAction.ReadValue<Vector2>().x;
        }

        player.almightyAction = almightyButtonAction.WasPressedThisFrame();
    }
}