using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    public float smallAcceleration = 45f;
    public float smallDeceleration = 25f;

    public float largeAcceleration = 12f;
    public float largeDeceleration = 15f;

    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.1f;

    private Rigidbody2D rb;
    private PlayerTransformation transformation;

    private float moveInput;
    private bool isGrounded;
    private bool jumpPressed;
    private bool preserveMomentum;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        transformation = GetComponent<PlayerTransformation>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpPressed = true;
        }
    }

    void FixedUpdate()
    {
        isGrounded = CheckGrounded();

        if (isGrounded)
        {
            preserveMomentum = false;
        }

        if (!preserveMomentum)
        {
            Move();
        }

        if (jumpPressed && isGrounded)
        {
            rb.velocity = new Vector2(
                rb.velocity.x,
                jumpForce
            );
        }

        jumpPressed = false;
    }

    bool CheckGrounded()
    {
        return rb.velocity.y <= 0.1f
            && rb.IsTouchingLayers(groundLayer)
            && Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            ) != null;
    }

    public void PreserveMomentumUntilLanding()
    {
        if (!CheckGrounded())
        {
            preserveMomentum = true;
        }
    }

    void Move()
    {
        float targetSpeed = moveInput * moveSpeed;

        if (transformation.CurrentForm == 2)
        {
            rb.velocity = new Vector2(
                targetSpeed, rb.velocity.y
            );

            return;
        }

        float acceleration;
        float deceleration;

        if (transformation.CurrentForm == 1)
        {
            acceleration = smallAcceleration;
            deceleration = smallDeceleration;
        }
        else
        {
            acceleration = largeAcceleration;
            deceleration = largeDeceleration;
        }

        float currentSpeed = Mathf.Clamp(
            rb.velocity.x, -moveSpeed, moveSpeed
        );

        float changeRate;

        if (moveInput == 0 || currentSpeed * moveInput < 0)
        {
            changeRate = deceleration;
        }
        else
        {
            changeRate = acceleration;
        }

        float newSpeed = Mathf.MoveTowards(
            currentSpeed,
            targetSpeed,
            changeRate * Time.fixedDeltaTime
        );

        rb.velocity = new Vector2(
            newSpeed, rb.velocity.y
        );
    }
}
