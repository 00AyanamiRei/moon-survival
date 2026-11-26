using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The camera follows the player with a fixed offset.
/// Third-person perspective.
///
/// Mouse controls:
/// - Right mouse button + mouse movement = rotate the camera around the player
/// - Scroll / Q-E = camera zoom
///
/// Settings:
/// - followOffset: the camera’s position relative to the player (0, 2, -5)
/// - smoothSpeed: tracking smoothness
/// </summary>
public class CameraFollower : MonoBehaviour
{
    [Header("Camera Follow Settings")]
    [SerializeField] private Transform target; // Player transform
    [SerializeField] private Vector3 followOffset = new Vector3(0, 2, -5);
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Mouse Control")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minZoom = 3f;
    [SerializeField] private float maxZoom = 20f;

    [Header("Look Ahead Settings")]
    [SerializeField] private float lookAheadDistance = 2f;
    [SerializeField] private bool enableLookAhead = true;

    [Header("Collision Avoidance")]
    [SerializeField] private LayerMask collisionLayer = 1; // Default layer
    [SerializeField] private float minCameraDistance = 1f;

    private Vector3 velocity = Vector3.zero;
    private Camera cam;
    private float currentDistance;
    private float rotationX = 0f;
    private float rotationY = 0f;

    private void Start()
    {
        InitializeCamera();
        currentDistance = followOffset.magnitude;
    }

    private void InitializeCamera()
    {
        cam = GetComponent<Camera>();
        if (cam == null)
        {
            cam = gameObject.AddComponent<Camera>();
            Debug.LogWarning("[CameraFollower] Camera component was missing, added new one");
        }

        // Automatically find the Player if the target is not set
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
                Debug.Log("[CameraFollower] Player found and set as target");
            }
            else
            {
                Debug.LogError("[CameraFollower] Player not found! Set target manually in Inspector");
                return;
            }
        }

        // Set as Main Camera
        if (cam.tag != "MainCamera")
        {
            gameObject.tag = "MainCamera";
        }

        Debug.Log("[CameraFollower] Camera initialized - Use Right Mouse + Move to rotate, Q/E to zoom");
    }

    /// <summary>
    /// Public method to set camera target (called from SceneSetup after Player is created)
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        Debug.Log($"[CameraFollower] Target set to: {newTarget.name}");
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        HandleMouseInput();
        FollowPlayer();
    }

    /// <summary>
    /// Mouse control handling (Input System).
    /// </summary>
    private void HandleMouseInput()
    {
        // Right-click – rotate the camera
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            rotationX += mouseDelta.x * mouseSensitivity * 0.1f;
            rotationY -= mouseDelta.y * mouseSensitivity * 0.1f;
            rotationY = Mathf.Clamp(rotationY, -30f, 60f); // Up/down angle limit
        }

        // Zoom - Mouse Scroll
        if (Mouse.current != null)
        {
            float scrollInput = Mouse.current.scroll.ReadValue().y;
            if (scrollInput != 0)
            {
                currentDistance -= scrollInput * zoomSpeed * 0.1f;
            }
        }

        // Zoom - Q/E keys
        if (Keyboard.current != null)
        {
            if (Keyboard.current.qKey.isPressed)
            {
                currentDistance += zoomSpeed * Time.deltaTime;
            }
            if (Keyboard.current.eKey.isPressed)
            {
                currentDistance -= zoomSpeed * Time.deltaTime;
            }
        }

        currentDistance = Mathf.Clamp(currentDistance, minZoom, maxZoom);
    }

    /// <summary>
    /// Follow the player by rotating the mouse.
    /// </summary>
    private void FollowPlayer()
    {
        // Calculate the camera’s position based on rotation and distance
        Quaternion rotation = Quaternion.Euler(rotationY, rotationX, 0);
        Vector3 offset = rotation * (Vector3.back * currentDistance + Vector3.up * 2f);
        Vector3 desiredPosition = target.position + offset;

        // Smooth camera movement (SmoothDamp for natural inertia)
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            1f / smoothSpeed
        );

        // The camera is facing the player (at chest level)
        Vector3 lookTarget = target.position + Vector3.up * 0.6f;
        transform.LookAt(lookTarget);
    }

    // ==================== DEBUG ====================

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(Screen.width - 220, 10, 210, 120));
        GUILayout.Label("=== Camera Control ===", new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold });
        GUILayout.Label($"Distance: {currentDistance:F1}");
        GUILayout.Label($"Rotation X: {rotationX:F1}°");
        GUILayout.Label($"Rotation Y: {rotationY:F1}°");
        GUILayout.Label("RMB + Move: Rotate");
        GUILayout.Label("Q/E or Scroll: Zoom");
        GUILayout.EndArea();
    }

    private void OnDrawGizmos()
    {
        if (target == null)
            return;

        // Drawing the camera position
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, 0.3f);

        // A line from the player to the camera
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(target.position, transform.position);
    }
}
