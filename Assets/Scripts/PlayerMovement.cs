using System;
using UnityEngine;
using UnityEngine.InputSystem;

enum AirState {grounded, jumping, falling, wallClung}

public class Player : MonoBehaviour
{
    private Rigidbody2D body;
    private PlayerInput input;
    private BoxCollider2D collider;
    private Animator anim;
    private float moveVal;
    private bool jumpPressed;
    private bool jumpWasPressed;
    private float coyoteTimer;
    private float jumpBufferTimer;
    public float acceleration;
    public float maxSpeed;
    public float jumpStrength;
    private float spriteScale = 3;
    private AirState airState = AirState.grounded;
    private bool grounded;
    private bool bottomCenterRay;
    private bool bottomLeftRay;
    private bool bottomRightRay;
    private bool leftCenterRay;
    private bool rightCenterRay;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = GetComponent<BoxCollider2D>();
        body = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(airState == AirState.grounded && Math.Abs(body.linearVelocityX)< maxSpeed/10)body.linearVelocityX = moveVal*.75f;
        if(Math.Abs(body.linearVelocityX) < maxSpeed) body.AddForceX(moveVal);
        
        // body.linearVelocityX = moveVal;
        RayCasts();
        AirStateCheck();
        JumpCheck();

        anim.SetBool("grounded", airState == AirState.grounded);
        anim.SetBool("wallClung", airState == AirState.wallClung);
        
        // Debug.Log(jumpPressed);
        // body.linearVelocity = new Vector2(Input.GetAxis("Horizontal")*30,body.linearVelocityY);
    }

    void OnMove(InputValue value)
    {
        // Debug.Log(value);
        // body.linearVelocity = value.Get<Vector2>();
        moveVal = value.Get<Vector2>()[0] * acceleration;

        if(value.Get<Vector2>()[0]>0.01) transform.localScale = new Vector2(spriteScale,spriteScale);
        if(value.Get<Vector2>()[0]<-0.01) transform.localScale = new Vector2(-spriteScale,spriteScale);

        anim.SetBool("walk", value.Get<Vector2>()[0] != 0);
        
        jumpPressed = value.Get<Vector2>()[1] > .5;
    }

    void RayCasts()
    {

        float distance = .02f;

        bottomCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x, transform.position.y - .01f),
            Vector2.down,
            distance
        );

        bottomLeftRay = Physics2D.Raycast(
            new Vector2(transform.position.x - (collider.size.x/2)*Math.Abs(transform.localScale.x), transform.position.y - .01f),
            Vector2.down,
            distance
        );

        bottomRightRay = Physics2D.Raycast(
            new Vector2(transform.position.x + (collider.size.x/2)*Math.Abs(transform.localScale.x), transform.position.y - .01f),
            Vector2.down,
            distance
        );

        leftCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x - (collider.size.x/2)*Math.Abs(transform.localScale.x) - .01f, transform.position.y + (collider.size.y/2)*transform.localScale.y),
            Vector2.left,
            distance
        );

        rightCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x + (collider.size.x/2)*Math.Abs(transform.localScale.x) + .01f, transform.position.y + (collider.size.y/2)*transform.localScale.y),
            Vector2.right,
            distance
        );
    }
    
    void AirStateCheck()
    {
        if (bottomLeftRay || bottomCenterRay || bottomRightRay)
        {
            airState = AirState.grounded;
            
            coyoteTimer = 0.12f;
        }
        else if (!bottomCenterRay && (leftCenterRay || rightCenterRay))
        {
            airState = AirState.wallClung;
        }
        else
        {
            airState = AirState.falling;
            coyoteTimer -= Time.deltaTime;
        }
    }

    void JumpCheck()
    {

        if (jumpPressed)
        {
            jumpBufferTimer = 0.12f;

        }
        else
        {
            jumpBufferTimer -= Time.deltaTime;
        }

        if (jumpBufferTimer > 0f && airState == AirState.wallClung)
        {

            if (leftCenterRay) body.linearVelocityX = jumpStrength * .86f;
            else if (rightCenterRay) body.linearVelocityX = -1 * jumpStrength * .86f;

            jumpBufferTimer = .1f;
            coyoteTimer = .1f;
        }

        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            body.linearVelocityY = jumpStrength;
            
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }

        if(jumpWasPressed && !jumpPressed && body.linearVelocityY>0f)
        {
            body.linearVelocityY *= .7f;
        }

        jumpWasPressed = jumpPressed;
    }

}
