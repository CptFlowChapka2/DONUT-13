using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Player : MonoBehaviour
{
    #region Singleton

    public static Player Instance;

    private void Awake()
    {
        Instance = this;
    }

    #endregion
    
    [SerializeField] private List<State> statesInit = new List<State>();
    public HashSet<State> states;
    public float orientation;
    public ActionState currentActionState;

    private InputReader inputReader;
    public Rigidbody rb;
    private MeshRenderer meshRenderer;

    [NonSerialized] public bool almightyAction;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderer = GetComponentInChildren<MeshRenderer>();
        states = statesInit.ToHashSet();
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
            StateMachine.Instance.onInterrupt.Invoke(InterruptType.TheButton);
            almightyAction = false;
        }
        
        StateMachine.Instance.ObserveAndUpdate();
        
        Vector3 movement = rb.linearVelocity;
        foreach (State state in states)
        {
            Vector2 force = state.Tick();
            movement += new Vector3(force.x, force.y, 0);
        }
        rb.linearVelocity = movement;
        ApplyConditionalOverride();
    }

    private Vector3 overrideMovement = Vector3.zero;
    private bool overrideOccurred = false;
    
    public void SetOverride(Vector3 newOverride)
    {
        overrideOccurred = true;
        overrideMovement = newOverride;
    }

    public void ApplyConditionalOverride()
    {
        if (!overrideOccurred) return;
        
        overrideOccurred = false;
        rb.linearVelocity = overrideMovement;
    }
    
    private void VerifyOrientation()
    {
        if (orientation < 0) meshRenderer.gameObject.transform.forward = Vector3.left;
        if (orientation > 0) meshRenderer.gameObject.transform.forward = Vector3.right;
    }
}
