using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2d body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2d>;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
