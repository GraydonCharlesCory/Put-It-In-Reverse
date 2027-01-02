using Unity.Mathematics;
using UnityEngine;

enum SnakeMode {inactive, patrollingLeft, patrollingRight, chasing, charging, attacking, caughtInNet}

public class Snake : MonoBehaviour
{
    private Rigidbody2D body;
    public Transform player;
    public float playerSightLength;
    private SnakeMode mode = SnakeMode.inactive;
    private Animator anim;
    public float jumpStrength;
    public float patrolSpeed;
    public float chaseAccel;
    public float playerDistanceToCharge;
    public float chargeStrength;
    public Vector2 leftPatrol;
    public Vector2 rightPatrol;
    public float timeToCharge;
    public float timeBetweenCharge;
    public float chargeGravityMultiplier;
    public float timeToEscapeNet;
    public bool startPatrolling;
    private RaycastHit2D leftCenterRay;
    private RaycastHit2D bottomLeftRay;
    private RaycastHit2D bottomCenterRay;
    private RaycastHit2D bottomRightRay;
    private RaycastHit2D rightCenterRay;
    private RaycastHit2D playerSightRay;
    private bool canShortenJump = true;

    private float chargeTimer;

    private float betweenChargeTimer;

    private float attackTimer;
    private bool stuckInNet;
    private float netTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(startPatrolling) ActivatePatrol();
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (stuckInNet)
        {
            body.linearVelocityX *= .95f;
            netTimer -= Time.deltaTime;
            if(netTimer <= 0) {
                stuckInNet = false;
                anim.SetBool("StuckInNet", false);
            }
        }
        else
        {
            Raycasts();
            float playerDistance = (player.transform.position - transform.position).magnitude;
            if(mode == SnakeMode.patrollingLeft || mode == SnakeMode.patrollingRight) Patrol(playerDistance);
            if(mode == SnakeMode.chasing) Chase(playerDistance);
            if(mode == SnakeMode.charging) Charge();
            if(mode == SnakeMode.attacking) Attack();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Net" && !stuckInNet)
        {
            stuckInNet = true;
            Destroy(other.gameObject);
            netTimer = timeToEscapeNet;
            anim.SetBool("StuckInNet", true);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.tag == "Net" && !stuckInNet)
        {
            stuckInNet = true;
            Destroy(other.gameObject);
            netTimer = timeToEscapeNet;
            anim.SetBool("StuckInNet", true);
        }
    }

    void Attack()
    {
        attackTimer += Time.deltaTime;
        
        
        if (bottomCenterRay && attackTimer > .5f)
        {
            body.gravityScale = 1;
            mode = SnakeMode.chasing;
            anim.SetBool("Attacking", false);

        }
        body.gravityScale = chargeGravityMultiplier;
        
    }
    void Charge()
    {
        chargeTimer -= Time.deltaTime;
        body.linearVelocityX = 0;
        if(chargeTimer < 0) {
            mode = SnakeMode.attacking;
            Vector3 chargeDirection = (new Vector3(player.transform.position.x, player.transform.position.y + 1f) - transform.position).normalized;
            body.linearVelocityX = chargeDirection.x * chargeStrength;
            body.linearVelocityY = chargeDirection.y * chargeStrength;
            betweenChargeTimer = timeBetweenCharge;
            attackTimer = 0;
            anim.ResetTrigger("Charging");
            anim.SetBool("Attacking", true);

            float dx = player.transform.position.x - transform.position.x;
            if(dx > .1) transform.localScale = new Vector3(-1, 1);
            else if(dx < .1) transform.localScale = new Vector3(1, 1);   
        }
    }
    void Chase(float playerDistance)
    {
        if(!playerSightRay && bottomCenterRay && playerDistance < playerDistanceToCharge && betweenChargeTimer < timeBetweenCharge) {
            mode = SnakeMode.charging;
            chargeTimer = timeToCharge;
            anim.SetTrigger("Charging");
        }
        betweenChargeTimer -= Time.deltaTime;
        float dx = player.transform.position.x - transform.position.x;
        float dy = player.transform.position.y - transform.position.y;
        // body.linearVelocityX = math.sign(dx) * chaseSpeed;
        body.AddForceX(math.sign(dx) * chaseAccel);


        if(dx > .1)
        {
            transform.localScale = new Vector3(-1, 1);
        }
        else if(dx < .1)
        {
            transform.localScale = new Vector3(1, 1);   
        }

        if(dy > 0 && body.linearVelocityY > 0 && canShortenJump == true) {
            body.linearVelocityY *= .7f;
            canShortenJump = false;
        }
           
        // Debug.Log((bool) bottomCenterRay);
        bool belowThreshold = math.abs(dy) > math.abs(dx) && dy > 0;
        bool blocked = leftCenterRay || rightCenterRay;
        bool onEdge = !bottomLeftRay || !bottomRightRay;
        bool tryJump =  belowThreshold || blocked || onEdge;

        if (bottomCenterRay && tryJump)
        {
            canShortenJump = true;
            body.linearVelocityY = jumpStrength;
        }
    }
    void Patrol(float playerDistance)
    {
        if(mode == SnakeMode.patrollingLeft)
        {
            if (!playerSightRay &&  playerDistance < playerSightLength && player.position.x < transform.position.x)
            {
                anim.SetBool("Chasing", true);
                mode = SnakeMode.chasing;
            }

            body.linearVelocityX = -patrolSpeed;
            if(leftPatrol.x > transform.position.x)
            {
                mode = SnakeMode.patrollingRight;
                transform.localScale = new Vector3(-1,1);
            }
        }
        if(mode == SnakeMode.patrollingRight)
        {
            if (!playerSightRay &&  playerDistance < playerSightLength && player.position.x > transform.position.x)
            {
                mode = SnakeMode.chasing;
            }

            body.linearVelocityX = patrolSpeed;
            if(rightPatrol.x < transform.position.x)
            {
                mode = SnakeMode.patrollingLeft;
                transform.localScale = new Vector3(1,1);
            }
        }
    }

    void Raycasts()
    {

        float distance = .02f;

        LayerMask mask = LayerMask.GetMask("Ground");
        
        bottomLeftRay = Physics2D.Raycast(
            new Vector2(transform.position.x - 0.5f, transform.position.y - .51f),
            Vector2.down,
            distance,
            mask
        );

        bottomCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x, transform.position.y - .51f),
            Vector2.down,
            distance,
            mask
        );

        bottomRightRay = Physics2D.Raycast(
            new Vector2(transform.position.x + 0.5f, transform.position.y - .51f),
            Vector2.down,
            distance,
            mask
        );

        leftCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x - .51f, transform.position.y + .5f),
            Vector2.left,
            distance,
            mask
        );

        rightCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x + .51f, transform.position.y + .5f),
            Vector2.right,
            distance,
            mask
        );
        
        
        // Vector3 playerDirection = (new Vector3(player.position.x, player.position.y + .5f) - transform.position).normalized;
        // Debug.Log(playerDirection);
        playerSightRay = Physics2D.Linecast(
            new Vector3(transform.position.x, transform.position.y),
            new Vector3(player.position.x, player.position.y + .5f),
            mask
        );

    }

    public void ActivatePatrol()
    {
        if(leftPatrol.x > transform.position.x)
        {
            mode = SnakeMode.patrollingRight;
            transform.localScale = new Vector3(-1,1);
        }
        else
        {
            mode = SnakeMode.patrollingLeft;
            transform.localScale = new Vector3(1,1);
        }
        // mode = SnakeMode.patrolling;
    }
    
    public void ActivateChase()
    {
        mode = SnakeMode.chasing;
    }
}
