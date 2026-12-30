using Unity.VisualScripting;
using UnityEngine;

public class CameraSmoothing : MonoBehaviour
{
    public GameObject player;
    private Rigidbody2D playerTransform;
    private PlayerMovement playerScript;

    public float aheadDistance;
    public float cameraSpeed;

    private Vector2 lookAhead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = player.GetComponent<Rigidbody2D>();
        playerScript = player.GetComponent<PlayerMovement>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.position = new Vector3(
            playerTransform.position.x + lookAhead.x,
            playerTransform.position.y + lookAhead.y,
            -10
        );

        float xOffset = 0;
        float yOffset = 0;
        if(playerScript.isWorking()) yOffset -= 2;

        lookAhead.x = Mathf.Lerp(lookAhead.x, aheadDistance * playerTransform.linearVelocityX + xOffset, cameraSpeed * Time.deltaTime);
        lookAhead.y = Mathf.Lerp(lookAhead.y, aheadDistance * playerTransform.linearVelocityY + yOffset, cameraSpeed * Time.deltaTime);
        // transform.position = Vector3.SmoothDamp(transform.position, new Vector3(playerTransform.position.x, playerTransform.position.y, -10), ref velocity, speed * Time.deltaTime);
        // this.transform.position = new Vector3(
        //     (playerTransform.position.x + 9*this.transform.position.x)/10,
        //     (playerTransform.position.y + 9*this.transform.position.y)/10,
        //     -10
        //     );
    }
}