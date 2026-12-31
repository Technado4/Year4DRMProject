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
    private int lastDirection = 1;
    
    
    public float playerSpeed;
    public float jumpForce;
    public int jumpFrames;
    public LayerMask groundMask;
    public LayerMask interactableMask;
    public bool holdingBox;

    public GameObject box;
    public MoneyManager moneyManager;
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
        if (holdingBox)
        {
            xspd *= 0.7f;
        }
        yspd = rb.linearVelocity.y;

        if (playerInput.actions["JumpAction"].IsPressed())
        {
            if (jumpFramesLeft > 0)
            {
                yspd = jumpForce;
                if (holdingBox)
                {
                    yspd *= 0.7f;
                }
                jumpFramesLeft--;
            }
        }

        if (direction != 0)
        {
            lastDirection = direction;
        }

        if (holdingBox)
        {
            rb.gravityScale = 1.5f;
        }
        else
        {
            rb.gravityScale = 1f;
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
    
    
    public void OnInteract()
    {
        if (holdingBox)
        {
           
            RaycastHit2D ray;
            if (lastDirection == 1)
            {
                ray = Physics2D.Raycast(transform.position, Vector2.right, 1f, interactableMask);
            }
            else
            {
                ray = Physics2D.Raycast(transform.position, Vector2.left, 1f, interactableMask);
            }
        
            if (ray.collider != null)
            {
                if (ray.collider.tag == "Stand")
                {
                    holdingBox = false; 
                    moneyManager.money += ray.collider.gameObject.GetComponent<StandPrices>().standPrice;
                }
            }
            else
            {
                GameObject newBox = Instantiate(box, new Vector2(transform.position.x+(lastDirection*0.5f), transform.position.y), Quaternion.identity);
                newBox.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(xspd+(2*lastDirection), yspd+2);
                holdingBox = false; 
            }
        }
        else
        {
            RaycastHit2D ray;
            if (lastDirection == 1)
            {
                ray = Physics2D.Raycast(transform.position, Vector2.right, 1f, interactableMask);
            }
            else
            {
                ray = Physics2D.Raycast(transform.position, Vector2.left, 1f, interactableMask);
            }
        
            if (ray.collider != null)
            {
                if (ray.collider.tag == "Box")
                {
                    holdingBox = true;
                    Destroy(ray.collider.gameObject);
                }
            }
        }
        
    }
}
