using UnityEngine;

public class EarthElement : ElementBase
{
    private Rigidbody2D rb;
    private PlayerMovement playerMovement;
    private bool nearHeavyObject = false;

    private float attackCooldown = 0.5f;
    [SerializeField] private Transform boulderPoint;
    [SerializeField] private GameObject[] boulders;
    private float cooldownTimer = Mathf.Infinity;

    public LogicScript logic;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
        logic = LogicScript.instance;
    }

    void Update()
    {
        if (!logic.shouldMove()) return;
        float moveInput = Input.GetAxisRaw("Horizontal");

        if (nearHeavyObject)
        {
            playerMovement.speedModifier = 0.5f; //Reduce speed while near box
        }
        else
        {
            playerMovement.speedModifier = 1f; //Normal speed
        }

        //Boulder
        if (Input.GetMouseButton(0) && cooldownTimer > attackCooldown && playerMovement.canAttack()) {
            Attack();
        }
        cooldownTimer += Time.deltaTime;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Heavy"))
        {
            //Check if contact point is from the side
            foreach (ContactPoint2D contact in collision.contacts)
            {
                Vector2 normal = contact.normal;
                //If the normal is mostly vertical (up or down), ignore it
                if (Mathf.Abs(normal.y) < 0.5f)
                {
                    nearHeavyObject = true;
                    return;
                }
            }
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

    private void Attack()
    {
        cooldownTimer = 0;

        int boulderIndex = FindBoulder();
        boulders[boulderIndex].transform.position = boulderPoint.position;
        boulders[boulderIndex].GetComponent<Boulder>().SetDirection(Mathf.Sign(transform.localScale.x));
    }

    private int FindBoulder()
    {
        for (int i = 0; i < boulders.Length; i++)
        {
            if (!boulders[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}
