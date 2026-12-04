using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player movement controller with WASD movement and Space jump.
/// Uses new Input System (UnityEngine.InputSystem).
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float groundDrag = 5f;
    [SerializeField] private float airDrag = 2f;
    [SerializeField] private float jumpCooldown = 0.2f;
    [SerializeField] private float groundCheckDistance = 0.5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float cameraRotationSpeed = 20f;

    [Header("Sprint Settings")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaDrainRate = 20f;
    [SerializeField] private float staminaRecoveryRate = 8f;
    [SerializeField] private float minStaminaToDrain = 10f;

    private PlayerInput playerInput;
    private Rigidbody rb;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private Vector2 moveInput;
    private bool isSprinting = false;
    private Vector3 spawnPosition;
    private bool isGrounded;
    private float jumpCooldownTimer = 0f;
    private float fallThreshold = -2f;
    private Transform cameraTransform;
    private float currentStamina;

    private Animator animator;


    private void Awake()
    {
        InitializeInput();
        InitializeRigidbody();
        FindCamera();

        animator = GetComponentInChildren<Animator>();
        Debug.Log($"[PlayerMovement] Animator found: {animator != null}");
    }

    private void Start()
    {
        spawnPosition = transform.position;
        currentStamina = maxStamina;
        Debug.Log("[PlayerMovement] Initialized - Stamina: " + currentStamina);
    }

    private void InitializeInput()
    {
        playerInput = GetComponent<PlayerInput>();
        if (playerInput == null)
        {
            Debug.LogWarning("[PlayerMovement] PlayerInput component not found; using direct keyboard input.");
            return;
        }

        if (playerInput.actions == null)
        {
            Debug.LogError("[PlayerMovement] PlayerInput has no Input Actions asset; using direct keyboard input.");
            return;
        }

        moveAction = playerInput.actions.FindAction("Move", false);
        jumpAction = playerInput.actions.FindAction("Jump", false);
        sprintAction = playerInput.actions.FindAction("Sprint", false);

        if (moveAction == null || jumpAction == null || sprintAction == null)
        {
            Debug.LogWarning("[PlayerMovement] One or more input actions are missing; missing actions will use direct keyboard input.");
        }
        else
        {
            Debug.Log("[PlayerMovement] Input System initialized (Move, Jump, Sprint)");
        }
    }

    private void InitializeRigidbody()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            Debug.LogWarning("[PlayerMovement] Rigidbody was missing, added new one");
        }

        rb.mass = 1;
        rb.linearDamping = groundDrag;
        rb.angularDamping = 0.05f;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        Debug.Log("[PlayerMovement] Rigidbody configured");
    }

    private void Update()
    {
        // Don't process input if game is not active
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive)
            return;

        HandleInput();
        CheckGroundStatus();
        UpdateDrag();
        UpdateJumpCooldown();
        UpdateStamina();
        CheckFallDeath();
        RotateTowardCamera();

        UpdateAnimations();
    }

    /// <summary>
    /// Update animator parameters based on movement state.
    /// Animation setup: Tools → Animation Setup → Configure Astronaut Animator
    /// States: Idle, Run, Jump_start, Jump_loop, Jump_end
    /// </summary>
    private void UpdateAnimations()
    {
        if (animator == null)
        {
            Debug.LogWarning("[PlayerMovement] Animator is NULL - animations won't play!");
            return;
        }

        // Calculate horizontal speed for animation blending
        Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        float speed = horizontalVel.magnitude;

        // Set animation parameters
        animator.SetFloat("Speed", speed);
        animator.SetBool("IsJumping", !isGrounded);

        // DEBUG: Uncomment to see animation state changes
        // Debug.Log($"[PlayerMovement] Speed: {speed:F2}, IsJumping: {!isGrounded}, GroundStatus: {(isGrounded ? "Grounded" : "Airborne")}");
    }

    /// <summary>
    /// Rotate player to face camera direction - forward/backward and left/right.
    /// </summary>
    private void RotateTowardCamera()
    {
        if (cameraTransform == null)
            return;

        // Get camera forward direction (ignore Y axis for pure horizontal rotation)
        Vector3 camForward = cameraTransform.forward;
        Vector3 cameraForward = new Vector3(camForward.x, 0, camForward.z).normalized;

        if (cameraForward.sqrMagnitude > 0.01f)
        {
            // Directly set player rotation to match camera's horizontal direction
            // This makes the character face exactly where the camera is pointing
            Quaternion targetRotation = Quaternion.LookRotation(cameraForward);
            transform.rotation = targetRotation;
        }
    }

    /// <summary>
    /// Find main camera in scene.
    /// </summary>
    private void FindCamera()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cameraTransform = cam.transform;
            Debug.Log("[PlayerMovement] Main Camera found");
        }
        else
        {
            Debug.LogWarning("[PlayerMovement] Main Camera NOT found!");
        }
    }

    /// <summary>
    /// Check if player fell off the map and reset game.
    /// </summary>
    private void CheckFallDeath()
    {
        if (transform.position.y < fallThreshold)
        {
            Debug.LogWarning("[PlayerMovement] Player fell! Respawning...");
            Respawn();
        }
    }

    private void Respawn()
    {
        // Reset position and speed — without reloading the scene
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = spawnPosition;
    }

    private void FixedUpdate()
    {
        // Don't apply movement if game is not active
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive)
            return;

        ApplyMovement();
    }

    private void HandleInput()
    {
        Keyboard keyboard = Keyboard.current;

        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }
        else if (keyboard != null)
        {
            float horizontal = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            float vertical = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            moveInput = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        }
        else
        {
            moveInput = Vector2.zero;
        }

        bool sprintPressed = sprintAction != null
            ? sprintAction.IsPressed()
            : keyboard != null && keyboard.leftShiftKey.isPressed;
        isSprinting = sprintPressed && isGrounded && moveInput.magnitude > 0.1f && currentStamina > minStaminaToDrain;

        bool jumpPressed = jumpAction != null
            ? jumpAction.WasPressedThisFrame()
            : keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
        if (jumpPressed)
        {
            Debug.Log($"[PlayerMovement] Space pressed! IsGrounded: {isGrounded}, CD: {jumpCooldownTimer}");
            if (isGrounded && jumpCooldownTimer <= 0)
            {
                Jump();
                jumpCooldownTimer = jumpCooldown;
            }
            else if (!isGrounded)
            {
                Debug.LogWarning("[PlayerMovement] Can't jump - not grounded!");
            }
            else if (jumpCooldownTimer > 0)
            {
                Debug.LogWarning($"[PlayerMovement] Jump on cooldown: {jumpCooldownTimer:F2}s");
            }
        }
    }

    /// <summary>
    /// Apply movement to Rigidbody using LOCAL coordinates (follows player rotation).
    /// </summary>
    private void ApplyMovement()
    {
        if (rb == null)
            return;

        // Current effective speed (sprint or normal)
        float currentMaxSpeed = isSprinting ? sprintSpeed : moveSpeed;

        // Movement direction in LOCAL coordinates (follow player rotation)
        Vector3 moveDirection = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized;

        // Current velocity
        Vector3 currentVel = rb.linearVelocity;

        // Horizontal velocity only
        Vector3 horizontalVel = new Vector3(currentVel.x, 0, currentVel.z);
        float currentSpeed = horizontalVel.magnitude;

        // Accelerate to max speed
        if (moveInput.magnitude > 0.01f)
        {
            if (currentSpeed < currentMaxSpeed)
            {
                float accel = isGrounded ? 15f : 5f;
                horizontalVel = Vector3.Lerp(
                    horizontalVel,
                    moveDirection * currentMaxSpeed,
                    accel * Time.fixedDeltaTime
                );
            }
            else
            {
                horizontalVel = moveDirection * currentMaxSpeed;
            }
        }
        else
        {
            // Decelerate when no input
            horizontalVel = Vector3.Lerp(horizontalVel, Vector3.zero, 10f * Time.fixedDeltaTime);
        }

        // Apply velocity, keep vertical component for gravity
        rb.linearVelocity = new Vector3(
            horizontalVel.x,
            currentVel.y,
            horizontalVel.z
        );
    }

    /// <summary>
    /// Jump: add impulse upward.
    /// </summary>
    private void Jump()
    {
        if (rb == null) return;

        // Set Y to zero before the jump, otherwise it accumulates
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        Debug.Log("[PlayerMovement] Jump!");
    }

    /// <summary>
    /// Check if player is grounded using raycast downward.
    /// </summary>
    private void CheckGroundStatus()
    {
        Vector3 rayOrigin = transform.position + Vector3.up * 0.05f;

        isGrounded = Physics.Raycast(rayOrigin, Vector3.down, 0.15f, groundLayer);

        // Fallback without LayerMask
        if (!isGrounded)
            isGrounded = Physics.Raycast(rayOrigin, Vector3.down, 0.15f);

        Debug.DrawRay(rayOrigin, Vector3.down * 0.15f, isGrounded ? Color.green : Color.red);
    }

    /// <summary>
    /// Update drag based on ground status.
    /// </summary>
    private void UpdateDrag()
    {
        if (rb == null)
            return;

        rb.linearDamping = isGrounded ? groundDrag : airDrag;
    }

    /// <summary>
    /// Update jump cooldown timer.
    /// </summary>
    private void UpdateJumpCooldown()
    {
        if (jumpCooldownTimer > 0)
        {
            jumpCooldownTimer -= Time.deltaTime;
        }
    }

    private void UpdateStamina()
    {
        if (isSprinting)
        {
            currentStamina -= staminaDrainRate * Time.deltaTime;
            currentStamina = Mathf.Max(0, currentStamina);

            if (currentStamina <= 0)
            {
                isSprinting = false;
                Debug.Log("[PlayerMovement] 😮 Витривалість закінчилася!");
            }
        }
        else
        {
            currentStamina += staminaRecoveryRate * Time.deltaTime;
            currentStamina = Mathf.Min(maxStamina, currentStamina);
        }
    }

    public float GetStaminaPercentage()
    {
        return currentStamina / maxStamina;
    }
}
