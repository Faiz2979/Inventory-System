using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float fallMultiplier = 2.5f;
    private Vector2 moveInput;

    [Header("Ground Check Settings")]
    [SerializeField] private float groundCheckRange = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    #region Reference Variables
    private Rigidbody2D rb;
    private Animator animator;
    private PlayerInput playerInput;
    #endregion
    private bool isGrounded;

    void OnEnable()
    {
        playerInput = new PlayerInput();
        playerInput.Player.Enable();
        playerInput.Player.Jump.performed += Jump;
        playerInput.Player.Move.performed += OnMove;
        playerInput.Player.Move.canceled += OnMove;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        Move();
        if(!isGrounded & rb.linearVelocityY < 0)
        {
            rb.gravityScale = fallMultiplier;
            animator.SetBool("IsFalling", true);
        }
        else
        {
            rb.gravityScale = 1f;
            animator.SetBool("IsFalling", false);
        }
    }
    private void Update()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckRange, groundLayer);
        animator.SetBool("IsGrounded", isGrounded);
    }
    void OnDisable()
    {
        playerInput.Player.Disable();
    }

    private void Move()
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveInput.x * moveSpeed;
        rb.linearVelocity = velocity;

        animator.SetFloat("Speed", Mathf.Abs(velocity.x));
    }

    private void Jump(InputAction.CallbackContext ctx)
    {
        Debug.Log(isGrounded);
        if (isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            animator.SetTrigger("Jump");
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckRange);
    }

}
