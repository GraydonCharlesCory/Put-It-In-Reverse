using UnityEngine;

public class Boulder : MonoBehaviour
{
    public Vector2 moveDirection;
    private Rigidbody2D body;
    private bool active = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (active)
        {
            body.AddForce(moveDirection);    
        }
        
    }
    
    public void Activatite()
    {
        active = true;
        body.gravityScale = 1;
    }
}
