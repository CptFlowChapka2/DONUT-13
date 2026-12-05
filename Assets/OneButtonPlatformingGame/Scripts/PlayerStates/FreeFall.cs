using System;
using Unity.Mathematics;
using UnityEngine;

public class FreeFall : PlayerState
{
    [SerializeField] private float airAccel;
    [SerializeField] private float gravitySpeed;
    [SerializeField] private float speedLimitBeforeNotAdding;
    [Range(0, 1)] [SerializeField] private float weightBrutality;

    private Vector3 movementWhenEnteringState;
    private float yPositionWhenEnteringState;

    private float t = 0;
    private float xSpeed;
    private float ySpeed;

    private void Awake()
    {
        stateDatas.framesDatas.execution = Int32.MaxValue;
    }

    public override void OnEnter()
    {
        player.meshRenderer.material.color = stateDatas.debugColor;
        
        movementWhenEnteringState = player.rb.linearVelocity;
        yPositionWhenEnteringState = player.transform.position.y;
        
        xSpeed = movementWhenEnteringState.x;
        ySpeed = movementWhenEnteringState.y;

        t = 0;
    }

    public override void OnExit()
    {
        
    }

    public override void OnUpdate()
    {
        t += Time.fixedDeltaTime;
        ySpeed = movementWhenEnteringState.y - gravitySpeed * t;

        //gestion en x
        if (player.orientation != 0)
        {
            //cas dans le même sens
            if ((xSpeed == 0 || (int)Mathf.Sign(player.orientation) == (int)Mathf.Sign(xSpeed)) && Mathf.Abs(xSpeed) < speedLimitBeforeNotAdding)
            {
                xSpeed = Mathf.MoveTowards(
                    xSpeed,
                    player.orientation * speedLimitBeforeNotAdding,
                    airAccel * Time.fixedDeltaTime
                );
            }
            //cas dans le sens inverse
            else if ((int)Mathf.Sign(player.orientation) != (int)Mathf.Sign(xSpeed))
            {
                float weight = Mathf.Clamp(-(Mathf.Abs((speedLimitBeforeNotAdding * player.orientation)*Time.fixedDeltaTime - xSpeed)) * weightBrutality + 2,1, Mathf.Infinity);
                xSpeed += airAccel * weight * player.orientation * Time.fixedDeltaTime;
            }
        }
        
        Vector3 velocity = new Vector3(xSpeed, ySpeed, 0f);
        player.currentSpeed = velocity.magnitude;
        player.currentDirection = velocity.normalized;
    }
    
    
}