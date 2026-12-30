using UnityEngine;

public class Disappear : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Activate()
    {
        int loopCount = 0;
        for (int i = transform.childCount-1; i >=0; i--)
        {
            loopCount++;
            Debug.Log(transform.GetChild(i).gameObject);
            Destroy(transform.GetChild(i).gameObject); // KILL THE CHILDREN
        } 
        Destroy(transform.gameObject);
    }
}
