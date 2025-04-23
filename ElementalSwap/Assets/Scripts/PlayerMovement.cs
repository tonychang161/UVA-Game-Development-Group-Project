using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 12f;
    public float speedModifier = 1f; // Speed modifier when pushing heavy objects

    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;
    public Vector2 boxSize;

    private Rigidbody2D rb;
    private Vector3 originalScale;

    private bool isGrounded;

    // Coyote Time
    public float coyoteTime = 0.1f;
    private float coyoteTimeCounter;

    // Jump Buffer
    public float jumpBufferTime = 0.1f;
    private float jumpBufferCounter;

    public LogicScript logic;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        originalScale = transform.localScale;
        boxSize = new Vector2(GetComponent<Collider2D>().bounds.size.x * 0.9f, 0.1f);
        logic = LogicScript.instance;
    }

    void Update()
    {
        // Ground Check
        isGrounded = false;
        if (Mathf.Abs(rb.velocity.y) < 1e-4f)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f);
        }
        if (rb.velocity.y <= 0) // Only check for ground when falling or standing
        {
            Collider2D hit = Physics2D.OverlapBox(groundCheck.position, boxSize, 0f, groundLayer);
            if (hit != null)
                isGrounded = true;
        }
        Debug.Log(isGrounded);
        Debug.Log(rb.velocity.y);

        float moveInput = Input.GetAxisRaw("Horizontal");

        // Coyote Time Logic
        if (isGrounded)
            coyoteTimeCounter = coyoteTime;
        else
            coyoteTimeCounter -= Time.deltaTime;

        // Jump Buffer Logic
        if (Input.GetButtonDown("Jump"))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        // Jump Logic
        if (coyoteTimeCounter > 0f && jumpBufferCounter > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
        }

        // Short jump if released early
        if (Input.GetButtonUp("Jump") && rb.velocity.y > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
        }

        // Apply movement
        Vector2 velocity = rb.velocity;
        velocity.x = moveInput * moveSpeed * speedModifier; //Apply speed modifier when pushing heavy objects
        rb.velocity = velocity;

        // Flip sprite
        if (moveInput != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveInput) * originalScale.x, originalScale.y, originalScale.z);
        }
    }
    public bool canAttack()
    {
        return true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Alter")
        {
            LogicScript.instance.nextLevel();
        }
    }

    // Draw the ground check box in the editor for debugging
    void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            // Match gizmo size to player's collider width
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                Vector2 calculatedSize = new Vector2(col.bounds.size.x * 0.9f, 0.1f);
                Gizmos.color = Color.red;
                Gizmos.DrawWireCube(groundCheck.position, calculatedSize);
            }
        }
    }
}
