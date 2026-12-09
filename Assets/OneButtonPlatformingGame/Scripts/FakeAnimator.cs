using UnityEngine;

public class FakeAnimator : MonoBehaviour
{
    public Transform mesh;
    public StateMachine stateMachine;
    private Player playerStates;
    public float t;
    
    public AnimationCurve jumpCurve;
    public Vector2 jumpSizes;
    
    public float fallSpeed;
    public Vector2 fallSizes;
    
    public AnimationCurve runCurve;
    public Vector2 runSizes;
    public float runSpeed;
    
    public AnimationCurve diveCurve;
    public Vector2 diveSizes;
    void Start()
    {
        playerStates = GetComponent<Player>();
    }

    
    void Update()
    {
        t = stateMachine.t / playerStates.playerState.stateTimeFrame.TotalTime();
        
        if (playerStates.cumulState.currentAction == ActionState.Jump)
        {
            float yScale = Mathf.Lerp(jumpSizes.x, jumpSizes.y, jumpCurve.Evaluate(t));
            mesh.localScale = new Vector3(mesh.localScale.x, yScale, mesh.localScale.z);
        }

        if (playerStates.currentDirection.y < 0f)
        {
            float yScale = Mathf.Lerp(fallSizes.x, fallSizes.y, fallSpeed * Time.deltaTime);
            mesh.localScale = new Vector3(mesh.localScale.x, yScale, mesh.localScale.z);
        }


        if (playerStates.orientation != 0f && playerStates.cumulState.currentAction == ActionState.None)
        {
            mesh.localRotation = Quaternion.Euler(30f, 90f * Mathf.Sign(playerStates.orientation), mesh.localRotation.z);
            // Quaternion rot = Quaternion.Lerp(mesh.localRotation,
            //     Quaternion.Euler(new Vector3(30f, 90f * Mathf.Sign(playerStates.orientation), mesh.localRotation.z)), Time.deltaTime * 5f);
            // mesh.localRotation = rot;
        }
        else
        {
            mesh.localRotation = Quaternion.Euler(mesh.localRotation.x, 180f, 0f);
        }

        if (playerStates.cumulState.currentAction == ActionState.Dive)
        {
            mesh.localRotation = Quaternion.Euler(-45f, 90f * Mathf.Sign(playerStates.orientation), mesh.localRotation.z);
            // Quaternion rot = Quaternion.Lerp(mesh.localRotation,
            //     Quaternion.Euler(new Vector3(-45f, 90f * Mathf.Sign(playerStates.orientation), mesh.localRotation.z)), Time.deltaTime * 10f);
            float yScale = Mathf.Lerp(diveSizes.x, diveSizes.y, diveCurve.Evaluate(t));
            mesh.localScale = new Vector3(mesh.localScale.x, yScale, mesh.localScale.z);
        }
    }
}
