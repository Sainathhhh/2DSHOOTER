using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Joystick Reference")]
    [SerializeField] private VariableJoystick movementJoystick; // Left joystick

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        // Get input from left joystick (movement)
        Vector2 moveInput = new Vector2(movementJoystick.Horizontal, movementJoystick.Vertical);

        if (moveInput.magnitude > 0.1f)
        {
            // Movement only - no rotation
            Vector2 movement = moveInput * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + movement);
        }
    }
}