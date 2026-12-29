using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    private bool left = false;
    private bool right = false;
    private int direction = 0;
    PlayerInput playerInput;
    Rigidbody2D rb;

    private float xspd;
    private float yspd;
    private int jumpFramesLeft = 0;
    
    
    public float playerSpeed;
    public float jumpForce;
    public int jumpFrames;
    public LayerMask groundMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = gameObject.GetComponent<PlayerInput>();
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        left = (playerInput.actions["LeftAction"].IsPressed());
        right = (playerInput.actions["RightAction"].IsPressed());
        direction = Convert.ToInt32(right) - Convert.ToInt32(left); 
        
        xspd = direction*playerSpeed;
        yspd = rb.linearVelocity.y;

        if (playerInput.actions["JumpAction"].IsPressed())
        {
            if (jumpFramesLeft > 0)
            {
                yspd = jumpForce;
                jumpFramesLeft--;
            }
        }

        if (isGrounded())
        {
            jumpFramesLeft = jumpFrames;
        }
        
        rb.linearVelocity = new Vector2(xspd, yspd);
    }

    private bool isGrounded()
    {
        RaycastHit2D ray = Physics2D.Raycast(transform.position, Vector2.down, 0.55f, groundMask);

        if (ray.collider != null)
        {
            return true;
        }
        return false;
    }
}
