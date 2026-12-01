using UnityEngine;

public class FreeFall : PlayerState
{
    [SerializeField] private float airAccel;
    [SerializeField] private float gravitySpeed;
    [SerializeField] private float speedLimitBeforeNotAdding;

    public override void OnEnter()
    {
        player.CurrentVerticalSpeed = gravitySpeed;
    }

    public override void OnExit()
    {
        player.CurrentVerticalSpeed = 0;
    }

    public override void OnUpdate()
    {
        if (Mathf.Approximately(Mathf.Sign(player.orientation), Mathf.Sign(player.currentHozizontalSpeed)))
        {
            if (Mathf.Abs(player.currentHozizontalSpeed) < speedLimitBeforeNotAdding)
            {
                player.currentHozizontalSpeed = Mathf.Clamp(
                    player.currentHozizontalSpeed + (airAccel * player.orientation * Time.fixedDeltaTime),
                    -speedLimitBeforeNotAdding, speedLimitBeforeNotAdding);
            }
        }
        else
        {
            float weight = 1+((speedLimitBeforeNotAdding * player.orientation) - player.currentHozizontalSpeed)*Time.fixedDeltaTime;
            
            player.currentHozizontalSpeed = Mathf.Clamp(
                player.currentHozizontalSpeed + (airAccel*weight* player.orientation * Time.fixedDeltaTime),
                -speedLimitBeforeNotAdding, speedLimitBeforeNotAdding);
        }
        
    }
}