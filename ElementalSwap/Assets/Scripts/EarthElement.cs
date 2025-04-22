using UnityEngine;

public class EarthElement : ElementBase
{
    private Rigidbody2D rb;
    private PlayerMovement playerMovement;
    private bool nearHeavyObject = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");

        if (nearHeavyObject && moveInput != 0)
        {
            //Reduce player speed while pushing/pulling
            rb.velocity = new Vector2(moveInput * (playerMovement.moveSpeed * 0.5f), rb.velocity.y);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Heavy"))
        {
            nearHeavyObject = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Heavy"))
        {
            nearHeavyObject = false;
        }
    }

    public override void OnSwitchTo()
    {
        base.OnSwitchTo();
        Debug.Log("Switched to Earth Element");
    }
}
