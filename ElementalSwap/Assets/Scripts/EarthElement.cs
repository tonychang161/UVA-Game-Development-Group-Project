using UnityEngine;

public class EarthElement : ElementBase
{
    private Rigidbody2D rb;
    private bool nearHeavyObject;
    private Rigidbody2D heavyObjectRb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (nearHeavyObject && Input.GetKey(KeyCode.E)) // E to push
        {
            Vector2 pushDirection = new Vector2(Input.GetAxisRaw("Horizontal"), 0);
            heavyObjectRb.velocity = new Vector2(pushDirection.x * 3f, heavyObjectRb.velocity.y);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Heavy"))
        {
            nearHeavyObject = true;
            heavyObjectRb = collision.gameObject.GetComponent<Rigidbody2D>();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Heavy"))
        {
            nearHeavyObject = false;
            heavyObjectRb = null;
        }
    }

    public override void OnSwitchTo()
    {
        base.OnSwitchTo();
        Debug.Log("Switched to Earth Element");
    }
}
