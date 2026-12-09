using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovment : MonoBehaviour
{
    [SerializeField] private InputActionReference Controls;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float sideSpeed = 0f;

    void Update()
    {
        Vector2 input = Controls.action.ReadValue<Vector2>();
        input = (input * sideSpeed * Time.deltaTime);

        rb.linearVelocity = new Vector3(input.x, 0, 0);

        if (rb.position.y < -1f)
        {
            //FindAnyObjectByType<GameManager>().EndGame();
        }
    }
}
