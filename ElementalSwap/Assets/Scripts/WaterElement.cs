using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterElement : MonoBehaviour
{

    private Rigidbody2D rb;
    private bool holdingSpace;
    public float swimUpForce = 3f;
    public float sinkSpeed = 3f;
    public float swimDrag = 3f;

    private bool isSwimming = false;
    private float _initialGravityScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        _initialGravityScale = rb.gravityScale;
    }

    void Update()
    {
        if (isSwimming)
        {
            HandleSwimming();
        }
    }

    void HandleSwimming()
    {
        rb.gravityScale = 0f; // Disable gravity in water
        rb.drag = swimDrag;

        if (Input.GetButton("Jump"))
        {
            rb.velocity = new Vector2(rb.velocity.x, swimUpForce); // Swim up
        }
        else
        {
            rb.velocity = new Vector2(rb.velocity.x, -sinkSpeed); // Gently sink
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            isSwimming = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            isSwimming = false;
            rb.gravityScale = _initialGravityScale;
            rb.drag = 0f;
        }
    }
}
