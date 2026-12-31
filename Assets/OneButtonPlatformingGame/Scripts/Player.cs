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
        playerTag=TagHandle.GetExistingTag("Player");
    }

    #endregion

    public CumulState cumulState;
    public PlayerState playerState;
    public bool playerDead=false;
    [NonSerialized]public TagHandle playerTag;

    public static TagHandle PlayerTag => instance.playerTag;

    public bool debugVisual = false;
    [SerializeField] private float absoluteMaxSpeed = 30;

    [NonSerialized]public int inputDir = 0;
    [NonSerialized] public int rightOriented = 1;
    
    [SerializeField] public Rigidbody rb;
    [SerializeField] public MeshRenderer meshRenderer;
    [SerializeField] public MeshFilter meshFilter;
    [SerializeField] public BoxCollider boxCollider;
    [SerializeField] public Animator animator;
    

    [NonSerialized] public Vector3 yColiderCenter;
    [NonSerialized] public Vector3 yColiderHeight;
    
    
    public Vector3 currentMovementVector;
    [SerializeField] private TMP_Text debugText;  
    public TextMeshPro onSceneDebugText;
    public bool showDebugOnScene = false;
    
    private void Start()
    {
        cumulState = new CumulState(false, false, ActionState.None);
        rb.linearVelocity = new Vector3(0.1f, 0.1f, 0);
        yColiderCenter = boxCollider.center;
        yColiderHeight = boxCollider.size;
    }

    private float deathTimer;
    [SerializeField]private float deathDuration;
    private void Update()
    {
        if (playerDead)
        {
            deathTimer += Time.deltaTime;
            if(deathTimer>=deathDuration)
            {
                deathTimer = 0;
                ResetPosition();
            }
        }
        if(cumulState.currentAction==ActionState.None)VerifyOrientation();
        debugText.text = playerState.name;
    }

    public void VerifyOrientation()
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
        playerDead = false;
        meshRenderer.enabled = true;
        
        StateMachine.instance.CheckForChange();
    }

    public void KillPlayer()
    {
        playerDead = true;
        meshRenderer.enabled = false;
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
    WallJump,
    SuperGroundPound,
    SUpperCut,
    SuperUpperCutReady,
    SlideWallBonk
}