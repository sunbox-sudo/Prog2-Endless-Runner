using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovment : MonoBehaviour
{
    [SerializeField] private InputActionReference Controls;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float forwardSpeed = 0f;
    [SerializeField] private float sideSpeed = 0f;

    void Update()
    {
        Vector2 input = Controls.action.ReadValue<Vector2>();

        input *= sideSpeed * Time.deltaTime;
        transform.Translate(new Vector3(input.x, 0, input.y), Space.Self);

        if (rb.position.y < -1f)
        {
            //FindAnyObjectByType<GameManager>().EndGame();

        }
    }
}
