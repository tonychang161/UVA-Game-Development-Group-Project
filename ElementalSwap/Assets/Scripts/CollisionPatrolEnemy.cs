using UnityEngine;

public class CollisionPatrolEnemy : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float damage;

    private bool movingLeft = true;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        //Apply constant horizontal velocity
        rb.velocity = new Vector2((movingLeft ? -1 : 1) * speed, rb.velocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only process walls
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Heavy"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Flip if hitting horizontally (left or right)
                if (Mathf.Abs(contact.normal.x) > 0.5f)
                {
                    movingLeft = !movingLeft;
                    Flip();
                    break; // Flip only once per collision
                }
            }
        }
    }

    private void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x = -scale.x;
        transform.localScale = scale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Fireball") || collision.CompareTag("Boulder"))
        {
            Deactivate();
        }
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
