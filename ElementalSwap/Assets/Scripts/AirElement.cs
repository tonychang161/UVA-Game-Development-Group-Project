using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirElement : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool holdingSpace;
    public float glidingSpeed;
    public float updraftForce = 8f; 
    public float _initialGravityScale;

    public LogicScript logic;

    private bool canUpdraft = true;
    private float updraftCooldown = 5f;
    private float updraftTimer = 0f;

    private PlayerMovement playerMovement; 
    public ParticleSystem glideParticles;
    public ParticleSystem updraftParticles;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        _initialGravityScale = rb.gravityScale;
        logic = LogicScript.instance;
        playerMovement = GetComponent<PlayerMovement>();
    }

    void Update()
    {

        if (!logic.shouldMove()) return;

        HandleGliding();
        HandleUpdraft();
        HandleCooldown();
    }

// void HandleGliding()
// {
//     var glidingInput = Input.GetButton("Jump");
//     if (glidingInput && rb.velocity.y <= 0)
//     {
//             rb.gravityScale = 0;
//             rb.velocity = new Vector2(rb.velocity.x, -glidingSpeed);
//             if(glideParticles != null){
//                 // Debug.Log(glideParticles);
//                 glideParticles.Play();
//             }
//         }
//     else
//     {
//         rb.gravityScale = _initialGravityScale;
//     //     if (glideParticles.isPlaying)
//     //         glideParticles.Stop();
//     // }}
//     }
// }
void HandleGliding()
{
    var glidingInput = Input.GetButton("Jump");

    if (glidingInput && rb.velocity.y <= 0)
    {
        rb.gravityScale = 0;
        rb.velocity = new Vector2(rb.velocity.x, -glidingSpeed);

        if (glideParticles != null && !glideParticles.isPlaying)
        {
            Debug.Log("Playing Glide Particles");
            glideParticles.Play(); // Only play if not already playing
        }
    }
    else
    {
        rb.gravityScale = _initialGravityScale;

        if (glideParticles != null && glideParticles.isPlaying)
        {
            glideParticles.Stop(); // Only stop if currently playing
        }
    }
}

// void HandleGliding()
// {
//     var glidingInput = Input.GetButton("Jump");
//     if (glidingInput && rb != null && rb.velocity.y <= 0)
//     {
//         rb.gravityScale = 0;
//         rb.velocity = new Vector2(rb.velocity.x, -glidingSpeed);

//         if (glideParticles != null)
//         {
//             Debug.Log("Trying to PLAY glide particles");
//             glideParticles.Play();
//         }
//         else
//         {
//             Debug.LogWarning("glideParticles is NULL!!!");
//         }
//     }
//     else
//     {
//         if (rb != null)
//             rb.gravityScale = _initialGravityScale;
        
//         if (glideParticles != null && glideParticles.isPlaying)
//         {
//             Debug.Log("Stopping glide particles");
//             glideParticles.Stop();
//         }
//     }
// }


void HandleUpdraft()
{
    if (Input.GetMouseButtonDown(0) && playerMovement != null && playerMovement.IsGrounded() && canUpdraft)
    {
        rb.velocity = new Vector2(rb.velocity.x, 0f);
        rb.AddForce(Vector2.up * updraftForce, ForceMode2D.Impulse);

        if (updraftParticles != null)
        {
            updraftParticles.Play();
        }

        canUpdraft = false;
        updraftTimer = updraftCooldown;
    }
}


    void HandleCooldown()
    {
        if (!canUpdraft)
        {
            updraftTimer -= Time.deltaTime;
            if (updraftTimer <= 0f)
            {
                canUpdraft = true;
            }
        }
    }

   void OnEnable()
    {
        // Make sure both particles are NOT running when we activate Air
        if (glideParticles != null && glideParticles.isPlaying)
        {
            glideParticles.Stop();
        }
        if (updraftParticles != null && updraftParticles.isPlaying)
        {
            updraftParticles.Stop();
        }
    }

void OnDisable()
{
    Debug.Log("AirElement DISABLED!");

    if (rb != null)
    {
        rb.gravityScale = _initialGravityScale;
    }
    if (glideParticles != null && glideParticles.isPlaying)
    {
        Debug.Log("Stopping glide particles");
        glideParticles.Stop();
    }
    if (updraftParticles != null && updraftParticles.isPlaying)
    {
        Debug.Log("Stopping updraft particles");
        updraftParticles.Stop();
    }
}


}
