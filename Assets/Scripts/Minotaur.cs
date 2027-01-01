using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Minotaur : MonoBehaviour
{
    private bool awake = false;

    public GameObject player;
    private Transform playerTransform;

    private Rigidbody2D body;

    public float acceleration;
    public float jumpStrength;
    private float spriteScale = 2;
    private BoxCollider2D collider;

    private RaycastHit2D leftCenterRay;
    private RaycastHit2D bottomCenterRay;
    private RaycastHit2D rightCenterRay;
    private RaycastHit2D leftUppperRay;
    private RaycastHit2D rightUpperRay;
    private RaycastHit2D leftLowerRay;
    private RaycastHit2D rightLowerRay;
    private Animator anim;
    private bool stuckInNet;
    private float netTimer;
    private bool canShortenJump;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = player.GetComponent<Transform>();
        body = GetComponent<Rigidbody2D>();
        collider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (stuckInNet)
        {
            body.linearVelocityX *= .95f;
            netTimer -= Time.deltaTime;
            if(netTimer <= 0) stuckInNet = false;
        }
        if (awake && !stuckInNet)
        {
            float dx = playerTransform.position.x - transform.position.x;
            float dy = playerTransform.position.y - transform.position.y;
            body.AddForceX(math.sign(dx) * acceleration);
            anim.SetBool("running", true);
            anim.SetBool("stuckInNet", false);


            if(dx > .1)
            {
                transform.localScale = new Vector3(-1 * spriteScale, spriteScale);
            }
            else if(dx < .1)
            {
                transform.localScale = new Vector3(spriteScale, spriteScale);   
            }

            if(dy > 0 && body.linearVelocityY > 0 && canShortenJump == true) {
                body.linearVelocityY *= .7f;
                canShortenJump = false;
            }

            Raycasts();            
            // Debug.Log((bool) bottomCenterRay);
            bool belowThreshold = math.abs(dy) > math.abs(dx) && dy > 0;
            bool blocked = leftUppperRay || rightUpperRay|| leftLowerRay|| rightLowerRay;
            bool onEdge = !leftCenterRay || !rightCenterRay;
            bool tryJump =  belowThreshold || blocked || onEdge;
            if (bottomCenterRay && tryJump)
            {
                canShortenJump = true;
                body.linearVelocityY = jumpStrength;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Net" && !stuckInNet)
        {
            stuckInNet = true;
            Destroy(other.gameObject);
            netTimer = 2;
            anim.SetBool("stuckInNet", true);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.tag == "Net" && !stuckInNet)
        {
            stuckInNet = true;
            Destroy(other.gameObject);
            netTimer = 2;
            anim.SetBool("stuckInNet", true);
        }
    }

    void Raycasts()
    {

        float distance = .02f;

        LayerMask mask = LayerMask.GetMask("Ground");
        
        leftCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x - (collider.size.x/2)*math.abs(transform.localScale.x), transform.position.y - .01f),
            Vector2.down,
            distance,
            mask
        );

        bottomCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x, transform.position.y - .01f),
            Vector2.down,
            distance,
            mask
        );

        rightCenterRay = Physics2D.Raycast(
            new Vector2(transform.position.x + (collider.size.x/2)*math.abs(transform.localScale.x), transform.position.y - .01f),
            Vector2.down,
            distance,
            mask
        );

        leftUppperRay = Physics2D.Raycast(
            new Vector2(transform.position.x - (collider.size.x/2)*math.abs(transform.localScale.x) - .01f, transform.position.y + (3*collider.size.y/4)*transform.localScale.y),
            Vector2.left,
            distance,
            mask
        );

        rightUpperRay = Physics2D.Raycast(
            new Vector2(transform.position.x + (collider.size.x/2)*math.abs(transform.localScale.x) + .01f, transform.position.y + (3*collider.size.y/4)*transform.localScale.y),
            Vector2.right,
            distance,
            mask
        );
        
        leftLowerRay = Physics2D.Raycast(
            new Vector2(transform.position.x - (collider.size.x/2)*math.abs(transform.localScale.x) - .01f, transform.position.y + (1*collider.size.y/4)*transform.localScale.y),
            Vector2.left,
            distance,
            mask
        );

        rightLowerRay = Physics2D.Raycast(
            new Vector2(transform.position.x + (collider.size.x/2)*math.abs(transform.localScale.x) + .01f, transform.position.y + (1*collider.size.y/4)*transform.localScale.y),
            Vector2.right,
            distance,
            mask
        );

    }

    public void WakeUp()
    {
        awake = true;
    }
}
