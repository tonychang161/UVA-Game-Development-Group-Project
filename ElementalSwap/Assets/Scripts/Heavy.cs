using UnityEngine;

public class Heavy : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform player;
    private PlayerMovement playerMovement;
    private ElementController elementController;
    private bool touchingPlayer = false;
    private bool grabbed = false;

    public float followSpeed = 50f; //How fast the box follows the player when grabbed
    public LogicScript logic;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        logic = LogicScript.instance;
    }

    void Update()
    {
        if (!logic.shouldMove()) return; 
        if (grabbed)
        {
            //Unlock X and follow player horizontally
            UnlockX();
            float playerHalfWidth = player.GetComponent<Collider2D>().bounds.extents.x;
            float rockHalfWidth = rb.GetComponent<Collider2D>().bounds.extents.x;

            float buffer = .1f;

            //Calculate target position at the edge of the player
            float edgeX = player.position.x + (playerHalfWidth + rockHalfWidth + buffer) * Mathf.Sign(player.localScale.x); 

            Vector2 targetPosition = new Vector2(edgeX, rb.position.y);
            rb.position = Vector2.MoveTowards(rb.position, targetPosition, followSpeed * Time.deltaTime);

            //Release grab if right-click released
            if (!Input.GetMouseButton(1))
            {
                grabbed = false;
            }
        }
        else
        {
            if (touchingPlayer && elementController != null && elementController.isElement("Earth"))
            {
                UnlockX(); //Allow pushing (box unlocked while touching player)
                
                //Grab logic
                if (Input.GetMouseButtonDown(1))
                {
                    grabbed = true;
                }
            }
            else
            {
                LockX(); //Lock X when not touching player and not grabbed
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            touchingPlayer = true;
            player = collision.transform; //Track player reference for pulling
            playerMovement = player.GetComponent<PlayerMovement>();
            elementController = player.GetComponent<ElementController>();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            touchingPlayer = false;

            //Only lock if not grabbed
            if (!grabbed)
            {
                LockX();
            }
        }
    }

    private void UnlockX()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void LockX()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
    }
}
