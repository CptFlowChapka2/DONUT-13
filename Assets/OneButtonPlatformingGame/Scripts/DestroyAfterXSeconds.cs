using System;
using UnityEngine;

public class DestroyAfterXSeconds : MonoBehaviour
{
    [SerializeField] private float maxTimer;
    private float timer;

    private void Awake()
    {
        timer = maxTimer;
    }

    void Update()
    {
        if(timer > 0)
            timer -= Time.deltaTime;

        if (timer <= 0)
        {
            Destroy(gameObject);
        }
        
    }
}
