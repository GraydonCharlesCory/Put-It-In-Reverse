using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Rigidbody2D body;
    private PlayerInput input;

    private float moveVal;
    private bool jumpPressed;
    private bool jumpWasPressed;

    private float coyoteTimer;
    private float jumpBufferTimer;
    public float acceleration;
    public float maxSpeed;
    public float jumpStrength;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Math.Abs(body.linearVelocityX) < maxSpeed)body.AddForceX(moveVal);
        // body.linearVelocityX = moveVal;
        JumpCheck();
        // Debug.Log(jumpPressed);
        // body.linearVelocity = new Vector2(Input.GetAxis("Horizontal")*30,body.linearVelocityY);
    }

    void OnMove(InputValue value)
    {
        // Debug.Log(value);
        // body.linearVelocity = value.Get<Vector2>();
        moveVal = value.Get<Vector2>()[0] * acceleration;

        jumpPressed = value.Get<Vector2>()[1] > .5;
    }

    

    void JumpCheck()
    {

        float distance = .2f;

        bool bottomCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x, transform.position.y - transform.localScale.y/2 - .01f),
            Vector2.down,
            distance
        );

        bool bottomLeftRay = Physics2D.Raycast(
            new Vector2(transform.position.x - transform.localScale.x/2 - .01f, transform.position.y - transform.localScale.y/2 - .01f),
            Vector2.down,
            distance
        );

        bool bottomRightRay = Physics2D.Raycast(
            new Vector2(transform.position.x + transform.localScale.x/2 + .01f, transform.position.y - transform.localScale.y/2 - .01f),
            Vector2.down,
            distance
        );

        bool leftCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x - transform.localScale.x/2 - .01f, transform.position.y),
            Vector2.left,
            distance
        );

        bool rightCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x + transform.localScale.x/2 + .01f, transform.position.y),
            Vector2.right,
            distance
        );


        if (bottomLeftRay || bottomCenterRay || bottomRightRay)
        {  
            coyoteTimer = 0.12f;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        if (jumpPressed)
        {
            jumpBufferTimer = 0.12f;

        }
        else
        {
            jumpBufferTimer -= Time.deltaTime;
        }

        if (jumpBufferTimer > 0f &&coyoteTimer > 0f)
        {
            if (leftCenterRay && bottomLeftRay && !bottomCenterRay && !bottomRightRay && !rightCenterRay)
            {
                body.linearVelocityX = jumpStrength * .86f;
            }

            if (!leftCenterRay && !bottomLeftRay && !bottomCenterRay && bottomRightRay && rightCenterRay)
            {
                body.linearVelocityX = -jumpStrength * .86f;
            }

            body.linearVelocityY = jumpStrength;
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        if(jumpWasPressed && !jumpPressed && body.linearVelocityY>0f)
        {
            body.linearVelocityY = body.linearVelocityY * .7f;
        }

        jumpWasPressed = jumpPressed;
    }

    void WallJumpCheck()
    {
        
    }
}
