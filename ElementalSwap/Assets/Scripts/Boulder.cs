using UnityEngine;

public class Boulder : MonoBehaviour
{
    [SerializeField] private float speed;
    private float direction;
    private float lifetime;

    private CircleCollider2D circleCollider;
    private Rigidbody2D rb;

    private void Awake()
    {
        circleCollider = GetComponent<CircleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        lifetime += Time.deltaTime;
        if (lifetime > 5) gameObject.SetActive(false);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Deactivate();
        }
    }

    public void SetDirection(float _direction)
    {
        lifetime = 0;
        direction = _direction;
        gameObject.SetActive(true);
        circleCollider.enabled = true;

        float localScaleX = transform.localScale.x;
        if (Mathf.Sign(localScaleX) != _direction)
            localScaleX = -localScaleX;

        transform.localScale = new Vector3(localScaleX, transform.localScale.y, transform.localScale.z);

        rb.velocity = new Vector2(direction * speed, rb.velocity.y);
    }
    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}