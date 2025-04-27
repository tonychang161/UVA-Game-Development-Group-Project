using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirElement : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool holdingSpace;
    public float glidingSpeed;

    public float _initialGravityScale;

    public LogicScript logic;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        _initialGravityScale = rb.gravityScale;
        logic = LogicScript.instance;
    }

    void Update()
    {
        if (!logic.shouldMove()) return;
        var glidingInput = Input.GetButton("Jump");
        if (glidingInput && rb.velocity.y <= 0){

            rb.gravityScale = 0;
            rb.velocity = new Vector2(rb.velocity.x, -glidingSpeed);
        
        }
        else{
            rb.gravityScale = _initialGravityScale;
        }
    }

    void OnDisable()
    {
        if (rb != null)
        {
            rb.gravityScale = _initialGravityScale;
        }
    }
}
