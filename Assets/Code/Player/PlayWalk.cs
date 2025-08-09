using UnityEngine;

public class PlayWalk : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 2f;
    private Rigidbody2D rb;
    private Vector2 movementDirection;

    public Joystick joystick; // Reference to the joystick

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Missing Rigidbody2D component. Please attach it to the GameObject.");
            return;
        }
        rb.gravityScale = 0;
        rb.freezeRotation = true;
    }

    void Update()
    {
        if (joystick != null)
        {
            movementDirection = joystick.Direction.normalized;
            Debug.Log($"Joystick Direction: {joystick.Direction}, Movement Direction: {movementDirection}"); // Debug
        }
        else
        {
            movementDirection = Vector2.zero;
            Debug.Log("Joystick is not assigned."); // Debug
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            if (movementDirection != Vector2.zero) // Move only if joystick is being used
            {
                rb.linearVelocity = movementDirection * movementSpeed;
                Debug.Log($"Velocity: {rb.linearVelocity}"); // Debug
            }
            else
            {
                rb.linearVelocity = Vector2.zero; // Stop movement when joystick is idle
            }
        }
        else
        {
            Debug.Log("Rigidbody2D is not assigned."); // Debug
        }
    }
}
