using UnityEngine;

public class playerControler : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpHigh = 50f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;
        
    private bool isGrounded = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        HandleJump();
        HandleMovement();
        isGrounded = Physics2D.OverlapCircle(
        groundCheck.position,
        0.2f,
        groundLayer
    );
    }

    private void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(
            moveX * moveSpeed,
            rb.linearVelocity.y
        );

        if (moveX > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveX < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpHigh
            );
            Debug.Log("Jump!");
        }
    }
}