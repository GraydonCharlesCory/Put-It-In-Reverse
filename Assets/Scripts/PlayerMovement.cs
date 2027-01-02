using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum Item {rope, net, other}
enum AirState {grounded, jumping, falling, wallClung, ropeClimbingUp, ropeClimbingDown, ropeClung, farFalling}

public class PlayerMovement : MonoBehaviour
{
    public float acceleration;
    public float maxSpeed;
    public float jumpStrength;
    
    public PauseMenu pauseMenu;
    public Inventory inventory;
    public AudioClip[] walkingSounds;
    public GameObject ropePrefab;
    public GameObject netPrefab;
    private Rigidbody2D body;
    private PlayerInput input;
    private BoxCollider2D collider;
    private Animator anim;
    // private AudioSource audioSource;
    private float moveVal;
    private bool jumpPressed;
    private bool downPressed;
    private bool jumpWasPressed;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private float spriteScale = 3;
    private AirState airState = AirState.grounded;
    private bool touchingRope;
    private bool bottomCenterRay;
    private bool bottomLeftRay;
    private bool bottomRightRay;
    private bool leftCenterRay;
    private bool rightCenterRay;
    private float workTimer;

    private bool stuckInNet = false;
    private int netStruggleCounter = 0;

    public float maxFall;
    private float fallPeak;

    private Item selectedItem;
    private float selectedItemDeployTime;
    private float walkSoundTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = GetComponent<BoxCollider2D>();
        body = GetComponent<Rigidbody2D>();
        input = GetComponent<PlayerInput>();
        anim = GetComponent<Animator>();
        // audioSource = GetComponent<AudioSource>();

        selectedItem = inventory.GetSelectedItem();
        selectedItemDeployTime = inventory.GetSelectedItemDeployTime();
    }

    void Update()
    {
        if(Keyboard.current.qKey.wasPressedThisFrame) {
            inventory.DecrementSelectedSlot();
            selectedItem = inventory.GetSelectedItem();
            selectedItemDeployTime = inventory.GetSelectedItemDeployTime();
            // Debug.Log(selectedItem);
        }
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            inventory.IncrementSelectedSlot();
            selectedItem = inventory.GetSelectedItem();
            selectedItemDeployTime = inventory.GetSelectedItemDeployTime();
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.tabKey.wasPressedThisFrame) pauseMenu.TriggerPause();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        if (stuckInNet)
        {
            if (netStruggleCounter > 50)
            {
                moveVal = 0;
                netStruggleCounter = 0;
                stuckInNet = false;
                anim.SetBool("stuckInNet", false);
            }
        } else {

            if(airState == AirState.grounded && math.abs(body.linearVelocityX) < math.abs(moveVal))body.linearVelocityX += moveVal/30;
            if(Math.Abs(body.linearVelocityX) < maxSpeed) body.AddForceX(moveVal);
            if(moveVal == 0 && airState == AirState.grounded) body.linearVelocityX *= .98f; 
            
            // body.linearVelocityX = moveVal;
            Raycasts();
            AirStateCheck();
            JumpCheck();
            RopeCheck();
            WorkCheck();
            FallKillCheck();
        }
        anim.SetBool("grounded", airState == AirState.grounded);
        anim.SetBool("wallClung", (airState == AirState.wallClung) || airState == AirState.ropeClung);
        anim.SetBool("ropeClimbing", airState == AirState.ropeClimbingUp);
        anim.SetBool("ropeSlide", airState == AirState.ropeClimbingDown);
        anim.SetBool("working", airState == AirState.grounded && downPressed);

        if(airState == AirState.grounded && math.abs(moveVal) > .2f && walkSoundTimer > .2)
        {
            // audioSource.PlayOneShot(walkingSounds[UnityEngine.Random.Range(0, walkingSounds.Length)]);
            walkSoundTimer = 0f;
        }
        else
        {
            walkSoundTimer += Time.deltaTime;
        }

        
        // Debug.Log(jumpPressed);
        // body.linearVelocity = new Vector2(Input.GetAxis("Horizontal")*30,body.linearVelocityY);
    }

    void OnMove(InputValue value)
    {
        // Debug.Log(value);
        // body.linearVelocity = value.Get<Vector2>();
        
        jumpPressed = value.Get<Vector2>()[1] > .5;
        downPressed = value.Get<Vector2>()[1] < -.5;

        if (!downPressed)
        {
            moveVal = value.Get<Vector2>()[0] * acceleration;
            if(value.Get<Vector2>()[0]>0.01) transform.localScale = new Vector2(spriteScale,spriteScale);
            if(value.Get<Vector2>()[0]<-0.01) transform.localScale = new Vector2(-spriteScale,spriteScale);
        }
        else
        {
            moveVal = 0;
        }

        anim.SetBool("walk", value.Get<Vector2>()[0] != 0);

        if(stuckInNet) netStruggleCounter++;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Rope")
        {
            body.linearVelocityX /= 2;
            touchingRope = true;
            body.gravityScale = 0;
        }
        if(other.tag == "Kill")
        {
            Die();
        }
        if(other.tag == "Treasure")
        {
            other.GetComponent<Treasure>().Collect();
        }
        if(other.tag == "Net" && !stuckInNet)
        {
            Destroy(other.gameObject);
            stuckInNet = true;
            anim.SetBool("stuckInNet", true);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.tag == "Net" && !stuckInNet)
        {
            stuckInNet = true;
            Destroy(other.gameObject);
            anim.SetBool("stuckInNet", true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.tag == "Rope")
        {
            body.gravityScale = 1;
            touchingRope = false;
        }
    }

    void WorkCheck()
    {
        if (downPressed && airState == AirState.grounded)
        {
            workTimer += Time.deltaTime;
            
        }
        else
        {
            workTimer = 0;
        }

        if (workTimer > selectedItemDeployTime)
        {
            workTimer = 0;
            switch (selectedItem)
            {
                case Item.rope:
                    inventory.RemoveSelectedItemAmount((int)PlaceRope(inventory.GetSelectedItemAmount()));
                    break;
                case Item.net:
                    // Debug.Log("placed net");
                    if(inventory.GetSelectedItemAmount() >= 1)inventory.RemoveSelectedItemAmount(PlaceNet());
                    break;
                case Item.other:
                    break;
            }
        }
    }

    float PlaceRope(float maxLength)
    {
        float ropeX = transform.position.x + transform.localScale.x/spriteScale;
        float ropeY = transform.position.y + 1;

        ropeX = math.round(ropeX - .5f) + .5f;
        ropeY = math.round(ropeY - .5f) + .5f;
        GameObject rope = Instantiate(ropePrefab, new Vector3(ropeX, ropeY, 0.5f), Quaternion.identity);
        rope.GetComponent<RopeSpawn>().SetMaxLength(maxLength);
        RaycastHit2D lengthCast = Physics2D.Raycast(
        new Vector2(ropeX, ropeY),
            Vector2.down,
            maxLength,
            LayerMask.GetMask("Ground")
        );
        float length;
        if (lengthCast) length = lengthCast.distance;
        else length = maxLength;
        if (length < 3) length = 0;
        // Debug.Log(length);
        return length;
    }

    int PlaceNet()
    {
        float netX = transform.position.x + transform.localScale.x/spriteScale;
        float netY = transform.position.y;

        GameObject net = Instantiate(netPrefab, new Vector3(netX, netY, 0.5f), Quaternion.identity);
        net.GetComponent<Rigidbody2D>().linearVelocityX = (transform.localScale.x/spriteScale)*1.5f;
        return 1;
    }

    public bool isWorking()
    {
        return workTimer > 0;
    } 

    void Raycasts()
    {

        float distance = .02f;

        LayerMask mask = LayerMask.GetMask("Ground");


        bottomCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x, transform.position.y - .01f),
            Vector2.down,
            distance,
            mask
        );

        bottomLeftRay = Physics2D.Raycast(
            new Vector2(transform.position.x - (collider.size.x/2)*Math.Abs(transform.localScale.x), transform.position.y - .01f),
            Vector2.down,
            distance,
            mask
        );

        bottomRightRay = Physics2D.Raycast(
            new Vector2(transform.position.x + (collider.size.x/2)*Math.Abs(transform.localScale.x), transform.position.y - .01f),
            Vector2.down,
            distance,
            mask
        );

        leftCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x - (collider.size.x/2)*Math.Abs(transform.localScale.x) - .01f, transform.position.y + (collider.size.y/2)*transform.localScale.y),
            Vector2.left,
            distance,
            mask
        );

        rightCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x + (collider.size.x/2)*Math.Abs(transform.localScale.x) + .01f, transform.position.y + (collider.size.y/2)*transform.localScale.y),
            Vector2.right,
            distance,
            mask
        );
    }
    
    void AirStateCheck()
    {
        if (bottomLeftRay || bottomCenterRay || bottomRightRay)
        {
            if(airState == AirState.farFalling) Die();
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

            if (leftCenterRay) body.linearVelocityX = jumpStrength * .8f;
            if (rightCenterRay) body.linearVelocityX = -1 * jumpStrength * .8f;

            body.linearVelocityY = jumpStrength* .8f;
        }

        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            body.linearVelocityY = jumpStrength;    
            
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
            // audioSource.PlayOneShot(walkingSounds[UnityEngine.Random.Range(0, walkingSounds.Length)]);
            // audioSource.PlayOneShot(walkingSounds[UnityEngine.Random.Range(0, walkingSounds.Length)]);
        }

        if(jumpWasPressed && !jumpPressed && body.linearVelocityY>0f)
        {
            body.linearVelocityY *= .7f;
        }

        jumpWasPressed = jumpPressed;
    }

    void RopeCheck()
    {
        if (touchingRope)
        {
            body.linearVelocityY = 0;
            if (jumpPressed)
            {
                body.linearVelocityY = 4;
                body.linearVelocityX = 0;
                airState = AirState.ropeClimbingUp;
            }
            else if (downPressed)
            {
                body.linearVelocityY = -6;
                body.linearVelocityX = 0;
                airState = AirState.ropeClimbingDown;
            }
            else
            {
                airState = AirState.ropeClung;
            }
        }
    }

    void FallKillCheck()
    {
        if(airState == AirState.falling)
        {
            if(transform.position.y > fallPeak)
            {
                fallPeak = transform.position.y;
            }
            if(fallPeak - transform.position.y > maxFall)
            {
                airState = AirState.farFalling;
            }
        }
        else
        {
            fallPeak = transform.position.y;
        }
    }

    void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }

}
