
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

    private CharacterController controller;
    private Vector3 velocity;

    private bool isTouchingWall;
    private int wallDirection;

    private bool isWallJumping;
    private bool canCutJump;

    private float jumpBufferCounter;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        CheckForWall();

        HandleMovement();

        // Variable jump height
        if (Input.GetButtonUp("Jump") && canCutJump && velocity.y > 0f)
        {
            velocity.y *= jumpCutMultiplier;
            canCutJump = false;
        }

        ApplyGravity();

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
        }
        else if (Physics.Raycast(transform.position, Vector3.left,
            out hit, wallCheckDistance, wallLayer))
        {
            isTouchingWall = true;
            wallDirection = -1;
        }
        else
        {
            isTouchingWall = false;
            wallDirection = 0;
        }
    }

    private void HandleMovement()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        // Jump buffering
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // Horizontal movement
        if (isWallJumping)
        {
            float targetSpeed = moveInput * moveSpeed;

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
            velocity.x = moveInput * moveSpeed;
        }

        // Wall jump
        if (jumpBufferCounter > 0f && isTouchingWall)
        {
            velocity.x = -wallDirection * wallJumpForceX;
            velocity.y = wallJumpForceY;

            isWallJumping = true;
            canCutJump = false;
            jumpBufferCounter = 0f;
        }
        // Normal ground jump
        else if (jumpBufferCounter > 0f && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);

            isWallJumping = false;
            canCutJump = true;
            jumpBufferCounter = 0f;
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

    private void KeepCharacterOnXAxis()
    {
        Vector3 currentPosition = transform.position;
        currentPosition.z = 0f;
        transform.position = currentPosition;
    }
}


//AI ASSISTED
