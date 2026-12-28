using Unity.VisualScripting;
using UnityEngine;

public class CameraSmoothing : MonoBehaviour
{
    public Rigidbody2D playerTransform;

    public float aheadDistance;
    public float cameraSpeed;

    private Vector2 lookAhead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(
            playerTransform.position.x + lookAhead.x,
            playerTransform.position.y + lookAhead.y,
            -10
        );
        lookAhead.x = Mathf.Lerp(lookAhead.x, aheadDistance * playerTransform.linearVelocityX, cameraSpeed * Time.deltaTime);
        lookAhead.y = Mathf.Lerp(lookAhead.y, aheadDistance * playerTransform.linearVelocityY, cameraSpeed * Time.deltaTime);
        // transform.position = Vector3.SmoothDamp(transform.position, new Vector3(playerTransform.position.x, playerTransform.position.y, -10), ref velocity, speed * Time.deltaTime);
        // this.transform.position = new Vector3(
        //     (playerTransform.position.x + 9*this.transform.position.x)/10,
        //     (playerTransform.position.y + 9*this.transform.position.y)/10,
        //     -10
        //     );
    }
}