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
    private float angleWhenEnteringState;

    private float t = 0;
    private float xSpeed;
    private float ySpeed;

    private void Awake()
    {
        stateTimeFrame.execution = Int32.MaxValue;
    }

    public override void OnEnter()
    {
        movementWhenEnteringState = player.rb.linearVelocity;
        yPositionWhenEnteringState = player.transform.position.y;
        
        angleWhenEnteringState = Vector3.Angle(movementWhenEnteringState, Vector3.right * movementWhenEnteringState.x);
        if (movementWhenEnteringState.y < 0) angleWhenEnteringState = -angleWhenEnteringState;
        angleWhenEnteringState = angleWhenEnteringState * Mathf.Deg2Rad;
        
        xSpeed = movementWhenEnteringState.x;
    }

    public override void OnExit()
    {
        
    }

    public override void OnUpdate()
    {
        t += Time.fixedDeltaTime;
        float yValue = yPositionWhenEnteringState +
                       movementWhenEnteringState.magnitude *
                       Mathf.Sin(angleWhenEnteringState) *
                       t - 
                       ((gravitySpeed * (t * t)) / 2f);
        
        float xValue = player.transform.position.x + player.currentDirection.x;
        

        ySpeed = movementWhenEnteringState.magnitude * Mathf.Sin(angleWhenEnteringState) - gravitySpeed * t;
        
        //gauche droite
        if (Mathf.Approximately(Mathf.Sign(player.orientation), Mathf.Sign(xSpeed)))
        {
            if (Mathf.Abs(xSpeed) < speedLimitBeforeNotAdding)
            {
                xSpeed = Mathf.Clamp(
                    xSpeed + (airAccel * player.orientation * Time.fixedDeltaTime),
                    -speedLimitBeforeNotAdding, speedLimitBeforeNotAdding);
            }
            
        }
        else
        {
            float weight = Mathf.Clamp(-(Mathf.Abs((speedLimitBeforeNotAdding * player.orientation)*Time.fixedDeltaTime - xSpeed)) * weightBrutality + 2,1, Mathf.Infinity);
            xSpeed += airAccel * weight * player.orientation * Time.fixedDeltaTime;
        }
        player.currentDirection = (new Vector3(xSpeed, yValue, 0) - player.transform.position).normalized;
        
        float speed = Mathf.Sqrt((xSpeed * xSpeed) + (ySpeed * ySpeed));
        player.currentSpeed = speed;
    }
    
    
}