using System;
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

    public float orientation = 0;
    private bool rightOriented = true;
    
    [SerializeField] public Rigidbody rb;
    [SerializeField] public MeshRenderer meshRenderer;

    public float currentSpeed;
    public Vector3 currentDirection;
    
    private void Start()
    {
        cumulState = new CumulState(false, false, ActionState.None);
        rb.linearVelocity = new Vector3(0.1f, 0.1f, 0);
    }
    
    private void Update()
    {
        VerifyOrientation();
    }

    private void VerifyOrientation()
    {
        if (orientation > 0)
        {
            meshRenderer.gameObject.transform.forward = Vector3.right;
            rightOriented = true;
        }
        else if (orientation < 0)
        {
            meshRenderer.gameObject.transform.forward = Vector3.left;
            rightOriented = false;
        }
    }


    public void ApplyVelocityChange()
    {
        rb.linearVelocity = currentDirection * currentSpeed;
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