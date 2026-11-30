using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private List<State> statesInit = new List<State>();
    CumulState cumulState;
    public float orientation;
    private ActionState currentActionState;

    private InputReader inputReader;
    private Rigidbody rb;
    private MeshRenderer meshRenderer;

    [NonSerialized] public bool almightyAction;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponentInChildren<MeshRenderer>();
        cumulState.states = statesInit.ToHashSet();
    }

    private void Start()
    {
        inputReader = InputReader.Instance;
    }

    private void Update()
    {
        VerifyOrientation();
    }

    private void FixedUpdate()
    {
        if (almightyAction)
        {
            //fait des trucs
            almightyAction = false;
        }
        
        Vector3 movement = rb.linearVelocity;
        foreach (State state in cumulState.states)
        {
            Vector2 force = state.Tick();
            movement += new Vector3(force.x, force.y, 0);
        }
        rb.linearVelocity = movement;
    }

    private void VerifyOrientation()
    {
        if (orientation < 0) meshRenderer.gameObject.transform.forward = Vector3.left;
        if (orientation > 0) meshRenderer.gameObject.transform.forward = Vector3.right;
    }
}

[Serializable]
public struct CumulState
{
    [SerializeField] public List<State> states;
}
