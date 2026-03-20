using UnityEngine;

public class BackgroundFollowCamera : MonoBehaviour
{
    [Header("Camera Reference")]
    public Transform cameraTransform;
    
    [Header("Follow Settings")]
    public bool followX = true; // Follow camera horizontally
    public bool followY = true; // Follow camera vertically
    public float parallaxEffect = 0f; // 0 = moves with camera, 0.5 = slower, 1 = doesn't move
    
    [Header("Position Offset")]
    public Vector3 offset = Vector3.zero; // Extra offset from camera
    
    private Vector3 startPosition;
    
    void Start()
    {
        // If no camera assigned, find the main camera
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
        
        startPosition = transform.position;
    }
    
    void FixedUpdate()
    {
        if (cameraTransform == null) return;
        
        // Calculate new position based on camera
        Vector3 newPosition = transform.position;
        
        if (followX)
        {
            // Follow camera X position with parallax effect
            float targetX = cameraTransform.position.x * (1 - parallaxEffect);
            newPosition.x = targetX + offset.x;
        }
        
        if (followY)
        {
            // Follow camera Y position with parallax effect
            float targetY = cameraTransform.position.y * (1 - parallaxEffect);
            newPosition.y = targetY + offset.y;
        }
        
        // Keep original Z position (or use offset)
        newPosition.z = startPosition.z + offset.z;
        
        transform.position = newPosition;
    }
}