using System;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    #region Singleton

    public static Player instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion

    public CumulState cumulState;
    public PlayerState playerState;

    public bool debugVisual = false;
    [SerializeField] private float absoluteMaxSpeed = 30;

    [NonSerialized]public int inputDir = 0;
    [NonSerialized] public int rightOriented = 1;
    
    [SerializeField] public Rigidbody rb;
    [SerializeField] public MeshRenderer meshRenderer;
    [SerializeField] public MeshFilter meshFilter;
    
    public Vector3 currentMovementVector;
    [SerializeField] private TMP_Text debugText;  
    public TextMeshPro onSceneDebugText;
    public bool showDebugOnScene = false;
    
    private void Start()
    {
        cumulState = new CumulState(false, false, ActionState.None);
        rb.linearVelocity = new Vector3(0.1f, 0.1f, 0);
    }
    
    private void Update()
    {
        VerifyOrientation();
        debugText.text = playerState.name;
    }

    private void VerifyOrientation()
    {
        if (inputDir > 0)
        {
            meshRenderer.gameObject.transform.forward = Vector3.right;
            rightOriented = 1;
        }
        else if (inputDir < 0)
        {
            meshRenderer.gameObject.transform.forward = Vector3.left;
            rightOriented = -1;
        }
       
    }


    public void ApplyVelocityChange()
    {
        rb.linearVelocity = currentMovementVector.normalized * Mathf.Clamp(currentMovementVector.magnitude, -absoluteMaxSpeed, absoluteMaxSpeed);
    }

    public void ResetPosition()
    {
        transform.position = new Vector3(0,0,transform.position.z);
        rb.linearVelocity = Vector3.zero;
        cumulState = new CumulState();
        StateMachine.instance.CheckForChange();
    }
}

[Serializable]
public struct CumulState
{
    public ActionState currentAction;
    public bool isGrounded;
    public bool isOnWall;

    public CumulState(bool a=false, bool b=false, ActionState c=ActionState.None)
    {
        isGrounded = a;
        isOnWall = b;
        currentAction = c;
    }
    public bool Equals(CumulState other)
    {
        if (isGrounded == other.isGrounded && isOnWall == other.isOnWall && currentAction == other.currentAction)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
}

public enum ActionState
{
    None,
    Jump,
    Dive,
    Slide,
    GroundPound,
    WallJump
}