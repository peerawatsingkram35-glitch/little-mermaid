using UnityEngine;

public class SwimmingController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f; // How fast the capsule rotates
    public float idleRotationSpeed = 3f; // How fast it returns to upward when idle
    
    [Header("Controls")]
    public KeyCode leftKey = KeyCode.A;
    public KeyCode rightKey = KeyCode.D;
    public KeyCode upKey = KeyCode.W;
    public KeyCode downKey = KeyCode.S;
    // Alternative: Also works with arrow keys
    public bool useArrowKeys = true;
    
    private Rigidbody2D rb;
    private Vector2 moveDirection = Vector2.zero;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Disable gravity for free movement
        rb.gravityScale = 0f;
    }
    
    void Update()
    {
        // Get input from player
        GetInput();
        
        // Rotate capsule to face movement direction or return to upward
        RotateTowardsMovement();
    }
    
    void FixedUpdate()
    {
        // Apply movement in all directions
        rb.linearVelocity = moveDirection * moveSpeed;
    }
    
    void GetInput()
    {
        moveDirection = Vector2.zero;
        
        // Check WASD keys
        if (Input.GetKey(leftKey))
        {
            moveDirection.x = -1f;
        }
        if (Input.GetKey(rightKey))
        {
            moveDirection.x = 1f;
        }
        if (Input.GetKey(upKey))
        {
            moveDirection.y = 1f;
        }
        if (Input.GetKey(downKey))
        {
            moveDirection.y = -1f;
        }
        
        // Also check arrow keys if enabled
        if (useArrowKeys)
        {
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                moveDirection.x = -1f;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                moveDirection.x = 1f;
            }
            if (Input.GetKey(KeyCode.UpArrow))
            {
                moveDirection.y = 1f;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                moveDirection.y = -1f;
            }
        }
        
        // Normalize diagonal movement so it's not faster
        moveDirection = moveDirection.normalized;
    }
    
    void RotateTowardsMovement()
    {
        // Check if player is actively moving
        if (moveDirection.magnitude > 0.1f)
        {
            // Player is moving - rotate towards movement direction
            float targetAngle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
            targetAngle -= 90f; // Adjust for capsule pointing up by default
            
            float currentAngle = transform.eulerAngles.z;
            float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotationSpeed * Time.deltaTime);
            
            transform.rotation = Quaternion.Euler(0, 0, newAngle);
        }
        else
        {
            // Player is idle - slowly rotate back to pointing upward (0 degrees)
            float currentAngle = transform.eulerAngles.z;
            float targetAngle = 0f; // 0 degrees = pointing up
            
            float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, idleRotationSpeed * Time.deltaTime);
            
            transform.rotation = Quaternion.Euler(0, 0, newAngle);
        }
    }
}