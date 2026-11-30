using UnityEngine;

public abstract class State : MonoBehaviour
{
    protected Player player = Player.Instance;
    public abstract void OnEnter();
    public abstract Vector2 Tick();
    public abstract void OnExit();
}


