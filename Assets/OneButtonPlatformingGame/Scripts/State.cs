using UnityEngine;

public abstract class State : MonoBehaviour
{
    [SerializeField] protected Player player;
    protected abstract void OnEnter();
    public abstract Vector2 Tick();
    protected abstract void OnExit();
}


