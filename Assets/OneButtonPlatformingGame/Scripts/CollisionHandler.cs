using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    #region Singleton

    public static CollisionHandler instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion

    
    [SerializeField] private Transform[] groundCheckPos = new Transform[]{};
    [SerializeField] private int valideHitForGround;
    
    [SerializeField] private Transform[] leftWallCheckPos = new Transform[]{};
    
    [SerializeField] private Transform[] rightWallCheckPos = new Transform[]{};
    [SerializeField] private int valideHitForWall;

    [Tooltip("puttin this value to 0 will make the value Epsilon")]
    [SerializeField] private float distToCheck = 0;


    private void OnCollisionEnter()
    {
        ReverifyCumulState(out var hits);
        StateMachine.instance.CheckForChange();
    }

    public void ReverifyCumulState(out (RaycastHit hit,bool hasValue)[][] hits)
    {
        Player.instance.cumulState.isGrounded = false;
        Player.instance.cumulState.isOnWall = false;
        hits = new (RaycastHit hit,bool hasValue)[3][];
        hits[0] = new (RaycastHit hit,bool hasValue)[groundCheckPos.Length];
        hits[1] = new (RaycastHit hit,bool hasValue)[leftWallCheckPos.Length];
        hits[2] = new (RaycastHit hit,bool hasValue)[rightWallCheckPos.Length];
        if (distToCheck == 0) distToCheck = Mathf.Epsilon;
        
        (int grounded, int wall) validpoint=(0,0);
        for (int i = 0; i < groundCheckPos.Length; i++)
        {

            hits[0][i].hit = new RaycastHit();
            hits[0][i].hasValue = false;
            if (!Physics.Raycast(groundCheckPos[i].position, Vector3.down, out var hit, distToCheck)) continue;
            validpoint.grounded++;
            hits[0][i].hit = hit;
            hits[0][i].hasValue = true;
        }
        for (int i = 0; i < rightWallCheckPos.Length; i++)
        {
            hits[2][i].hit = new RaycastHit();
            hits[2][i].hasValue = false;
            if (!Physics.Raycast(rightWallCheckPos[i].position, Vector3.right, out var hit, distToCheck)) continue;
            validpoint.wall++;
            hits[2][i].hit = hit;
            hits[2][i].hasValue = true;
        }
        for (int i = 0; i < leftWallCheckPos.Length; i++)
        {
            hits[1][i].hit = new RaycastHit();
            hits[1][i].hasValue = false;
            if (!Physics.Raycast(leftWallCheckPos[i].position, Vector3.left, out var hit, distToCheck)) continue;
            validpoint.wall++;
            hits[1][i].hit = hit;
            hits[1][i].hasValue = true;
        }
        
        
        if (validpoint.grounded >= valideHitForGround) Player.instance.cumulState.isGrounded = true;
        if (validpoint.wall >= valideHitForWall) Player.instance.cumulState.isOnWall = true;
    }
    
    
}