using UnityEngine;

[Tooltip("Controls basic movement of a 2D platformer character.")]
[RequireComponent(typeof(CharacterController))]
public class MySimpleCharacterController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float jumpForce = 4f;
    public float gravity = -35f;

    [Header("Jump Height")]
    [Range(0.1f, 1f)]
    public float jumpCutMultiplier = 0.7071f;

    [Header("Wall Jump Settings")]
    public float wallJumpForceX = 12f;
    public float wallJumpForceY = 14f;
    public float wallCheckDistance = 0.6f;
    public LayerMask wallLayer;

    [Header("Wall Jump Control")]
    public float horizontalDeceleration = 14f;
    public float airControl = 1f;

    [Header("Jump Settings")]
    public float jumpBufferTime = 0.15f;
    [Tooltip("How long after walking off a ledge the player can still ground-jump.")]
    public float coyoteTime = 0.1f;

    // ---------- Wall Slide ----------
    [Header("Wall Slide")]
    public bool enableWallSlide = true;
    [Tooltip("Max downward speed while sliding on a wall.")]
    public float wallSlideSpeed = 3f;
    [Tooltip("If true, the player must hold toward the wall to slide.")]
    public bool requireInputTowardWall = false;

    // ---------- Dash ----------
    [Header("Dash")]
    public float dashSpeed = 22f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 0.4f;
    [Tooltip("How much gravity affects the dash. 0 = flat dash, 1 = full gravity (arc).")]
    [Range(0f, 1f)]
    public float dashGravityMultiplier = 0.5f;
    [Tooltip("Refill the air dash when the player wall jumps.")]
    public bool refreshDashOnWallJump = true;

    // ---------- NEW: Dash Effects ----------
    [Header("Dash Effects")]
    [Tooltip("Particle system that plays while dashing (child of the player).")]
    public ParticleSystem dashParticles;

    private CharacterController controller;
    private Vector3 velocity;

    private bool isTouchingWall;
    private int wallDirection;

    private bool isWallJumping;
    private bool canCutJump;

    private float jumpBufferCounter;
    private float coyoteCounter;

    private int lastLoggedColliderID = -1;

    private int facingDirection = 1;
    private bool isDashing;
    private bool dashAvailable = true;
    private float dashTimer;
    private float dashCooldownTimer;
    private int dashDirection = 1;

    // Frost (slow / freeze) support
    private FrostStatus frost;
    private float Slow => frost != null ? frost.SpeedMultiplier : 1f;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        frost = GetComponent<FrostStatus>();
    }

    private void Update()
    {
        CheckForWall();

        // Frozen: no input, but still fall
        if (frost != null && frost.IsFrozen)
        {
            UpdateFrozen();
            return;
        }

        UpdateFacing();
        HandleDashInput();

        // Dashing into a wall in the air cancels the dash so a wall jump is instant
        if (isDashing && !controller.isGrounded && isTouchingWall && wallDirection == dashDirection)
        {
            EndDash(true);
        }

        if (isDashing)
        {
            // Dash temporarily overrides normal movement and gravity.
            UpdateDash();
        }
        else
        {
            HandleMovement();

            // Variable jump height
            if (KeyBindings.GetUp(PlayerAction.Jump) && canCutJump && velocity.y > 0f)
            {
                velocity.y *= jumpCutMultiplier;
                canCutJump = false;
            }

            ApplyGravity();
            HandleWallSlide(); // must run after gravity so it can clamp the fall speed
        }

        controller.Move(velocity * Time.deltaTime);

        KeepCharacterOnXAxis();
    }

    private void CheckForWall()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.right,
            out hit, wallCheckDistance, wallLayer))
        {
            isTouchingWall = true;
            wallDirection = 1;

            LogWallDetection(hit);
        }
        else if (Physics.Raycast(transform.position, Vector3.left,
            out hit, wallCheckDistance, wallLayer))
        {
            isTouchingWall = true;
            wallDirection = -1;

            LogWallDetection(hit);
        }
        else
        {
            isTouchingWall = false;
            wallDirection = 0;
            lastLoggedColliderID = -1;
        }
    }

    private void LogWallDetection(RaycastHit hit)
    {
        int colliderID = hit.collider.GetInstanceID();

        if (colliderID != lastLoggedColliderID)
        {
            Debug.Log(
                "WALL DETECTED: " + hit.collider.name +
                " | Layer: " +
                LayerMask.LayerToName(hit.collider.gameObject.layer)
            );

            lastLoggedColliderID = colliderID;
        }
    }

    private void HandleMovement()
    {
        float moveInput = KeyBindings.Horizontal();

        // Jump buffering
        if (KeyBindings.GetDown(PlayerAction.Jump))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // Coyote time: refills while grounded, counts down once airborne
        if (controller.isGrounded)
        {
            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        // Horizontal movement
        if (isWallJumping)
        {
            float targetSpeed = moveInput * moveSpeed * Slow;

            // Smoothly transition from wall-jump momentum
            // back to normal movement
            velocity.x = Mathf.MoveTowards(
                velocity.x,
                targetSpeed,
                horizontalDeceleration * airControl * Time.deltaTime
            );

            if (Mathf.Abs(velocity.x - targetSpeed) < 0.1f)
            {
                isWallJumping = false;
            }
        }
        else
        {
            velocity.x = moveInput * moveSpeed * Slow;
        }

        // Wall jump
        if (jumpBufferCounter > 0f && isTouchingWall && !controller.isGrounded && coyoteCounter <= 0f)
        {
            velocity.x = -wallDirection * wallJumpForceX;
            velocity.y = wallJumpForceY;

            isWallJumping = true;
            canCutJump = false;
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;

            if (refreshDashOnWallJump)
            {
                dashAvailable = true;
            }
        }
        // Normal ground jump
        else if (jumpBufferCounter > 0f && (controller.isGrounded || coyoteCounter > 0f))
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);

            isWallJumping = false;
            canCutJump = true;
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }
    }

    private void ApplyGravity()
    {
        if (!controller.isGrounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }
        else if (velocity.y < 0f)
        {
            velocity.y = 0f;

            // Reset wall jump state after landing
            isWallJumping = false;
            canCutJump = false;
        }
    }

    // ---------- Wall Slide ----------
    private void HandleWallSlide()
    {
        if (!enableWallSlide) return;
        if (!isTouchingWall) return;
        if (controller.isGrounded) return;
        if (velocity.y > 0f) return; // still rising (jump / wall jump), don't slide

        if (requireInputTowardWall)
        {
            float moveInput = KeyBindings.Horizontal();
            if (Mathf.Sign(moveInput) != wallDirection || moveInput == 0f) return;
        }

        // Clamp fall speed so the player slides slowly down the wall.
        if (velocity.y < -wallSlideSpeed)
        {
            velocity.y = -wallSlideSpeed;
        }
    }

    // ---------- Dash ----------
    private void UpdateFacing()
    {
        float moveInput = KeyBindings.Horizontal();

        if (moveInput > 0f) facingDirection = 1;
        else if (moveInput < 0f) facingDirection = -1;
    }

    private void HandleDashInput()
    {
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        // Refill the dash when grounded (and not mid-dash)
        if (controller.isGrounded && !isDashing)
        {
            dashAvailable = true;
        }

        if (KeyBindings.GetDown(PlayerAction.Dash) && !isDashing && dashAvailable && dashCooldownTimer <= 0f)
        {
            StartDash();
        }
    }

    private void StartDash()
    {
        isDashing = true;
        dashAvailable = false;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;
        dashDirection = facingDirection;

        // Cancel wall jump / jump-cut state so nothing fights the dash
        isWallJumping = false;
        canCutJump = false;
        jumpBufferCounter = 0f;
        coyoteCounter = 0f; // dashing never grants a late ground jump

        velocity.y = 0f;

        // Dash particles
        if (dashParticles != null)
        {
            // Point the particles backward, opposite the dash direction
            var shape = dashParticles.shape;
            shape.rotation = new Vector3(0f, dashDirection > 0 ? -90f : 90f, 0f);

            dashParticles.Play();
        }
    }

    private void UpdateDash()
    {
        velocity.x = dashDirection * dashSpeed * Slow;

        // Keep buffering jump presses during the dash so a wall jump isn't missed
        if (KeyBindings.GetDown(PlayerAction.Jump))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // Gravity still applies during the dash (scaled), so it curves instead of going flat
        if (!controller.isGrounded)
        {
            velocity.y += gravity * dashGravityMultiplier * Time.deltaTime;
        }
        else if (velocity.y < 0f)
        {
            velocity.y = 0f;
        }

        dashTimer -= Time.deltaTime;

        if (dashTimer <= 0f)
        {
            EndDash(false);
        }
    }

    private void EndDash(bool hitWall)
    {
        isDashing = false;

        // Stop emitting, but let existing particles fade out
        if (dashParticles != null)
        {
            dashParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        if (hitWall)
        {
            // Stop pushing into the wall so a wall jump / slide can take over
            velocity.x = 0f;
        }
        else
        {
            // Hand control back at normal speed so there's no big speed pop
            velocity.x = dashDirection * moveSpeed * Slow;
        }
    }

    // ---------- Frost ----------
    private void UpdateFrozen()
    {
        // Cancel an active dash
        if (isDashing)
        {
            isDashing = false;

            if (dashParticles != null)
            {
                dashParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        velocity.x = 0f;
        jumpBufferCounter = 0f;

        ApplyGravity();
        controller.Move(velocity * Time.deltaTime);
        KeepCharacterOnXAxis();
    }

    private void KeepCharacterOnXAxis()
    {
        Vector3 currentPosition = transform.position;
        currentPosition.z = 0f;
        transform.position = currentPosition;
    }
}
