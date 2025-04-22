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

        if (nearHeavyObject)
        {
            playerMovement.speedModifier = 0.5f; // Reduce speed while near box
        }
        else
        {
            playerMovement.speedModifier = 1f; // Normal speed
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
