using System;
using System.Net.Sockets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.Android;
using UnityEngine.Rendering;

public class obstecle_box : MonoBehaviour
{
    [SerializeField] private SpawnObstecle mngr;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GameObject player;
    [SerializeField] private float destroyOffset = 0f;
    public bool isOnDebug;
    public UnityEvent Hit;
    private float speed 
    {
        get => mngr.Speed;
    }

    private void OnEnable()
    {
        //TODO: random ize start postion

        //TODO: enable rb, box colider & mesh rednderer (AND disbale them as standard in prefab)
    }

    private void Move()
    {
        rb.linearVelocity = new Vector3(0f, 0f, -speed);
    }

    private bool isPastPlayer()
    {
        float pPosZ = player.transform.position.z;
        if ((pPosZ + destroyOffset) > transform.position.z)
            return true;
        return false;
    }

    private void Update()
    {
        if (isOnDebug) Hit.Invoke();
        Move();
        if (isPastPlayer())
            Destroy(gameObject);
    }
    private void OnTriggerEnter(Collider other)
    {
        // Hit.Invoke();
    }
}
