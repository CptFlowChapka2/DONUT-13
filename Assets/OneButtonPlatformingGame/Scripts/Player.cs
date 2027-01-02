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
                transform.position = new Vector3(0,0,transform.position.z);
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
        if(playerDead)return;
        CollisionHandler.instance.ReverifyCumulState(out var hits);
        StateMachine.instance.CheckForChange();
        (int left, int right) answer=(0,0);
        
        for (var i = 0; i < hits.Length; i++)
        {
            for (var i1 = 0; i1 < hits[i].Length; i1++)
            {
                if (!hits[i][i1].hasValue) continue;
                if (CollisionHandler.instance.groups[i].dirToCheck == Vector3.left) answer.left++;
                if (CollisionHandler.instance.groups[i].dirToCheck == Vector3.right) answer.right++;
            }
        }
        

        
        if(cumulState.isOnWall)currentMovementVector.x = (answer.left>=answer.right) switch {
            true => Math.Sign(currentMovementVector.x)==-1 ? 0 : currentMovementVector.x ,
            false => Math.Sign(currentMovementVector.x)==1 ? 0 : currentMovementVector.x
        } ;
        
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