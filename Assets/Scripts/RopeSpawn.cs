using Unity.VisualScripting;
using UnityEngine;

public class RopeSpawn : MonoBehaviour
{
    public float length;
    public float maxLength;
    private BoxCollider2D collider;
    private SpriteRenderer ropeTop;
    private SpriteRenderer ropeBody;
    private float ropeSpriteLength = 1;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        collider = transform.GetComponentInChildren<BoxCollider2D>();
        SpriteRenderer[] ropesprites = transform.GetComponentsInChildren<SpriteRenderer>();

        LayerMask mask = LayerMask.GetMask("Ground");


        RaycastHit2D lengthCast = Physics2D.Raycast(
            new Vector2(transform.position.x, transform.position.y),
            Vector2.down,
            maxLength,
            mask
        );

        if (lengthCast) length = lengthCast.distance;
        else length = maxLength;
        if (length < 3)
        {
            Destroy(this.gameObject);
        }
        // Debug.Log(transform.name + ": " + length);

        if (ropesprites[0].sprite.name == "Rope Top")
        {
            ropeTop = ropesprites[0]; // yes this code sucks
            ropeBody = ropesprites[1];
        }
        else
        {
            ropeTop = ropesprites[1];
            ropeBody = ropesprites[0];
        }

        collider.transform.localScale = new Vector3(0.3426f, length, 1f);
        collider.transform.localPosition = new Vector3(0, -1*(length-2)/2, 0f);

        for(float i = 1; i < length; i += 1)
        {
            Invoke("SetRopeSpriteLengthGrow", .1f*i);
            
        }
        // Invoke("SetRopeSpriteLengthMax", length * .1f);
    }

    void SetRopeSpriteLengthGrow()
    {
        ropeBody.size = new Vector2(0.1875f, -1*ropeSpriteLength - .5f);
        ropeSpriteLength+=1;
    }

    void SetRopeSpriteLengthMax()
    {
        ropeBody.size = new Vector2(0.1875f, -1*length);
    }

    public void SetMaxLength(float maxLength)
    {
        this.maxLength = maxLength;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
