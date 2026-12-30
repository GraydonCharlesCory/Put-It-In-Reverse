using UnityEngine;
using UnityEngine.Events;

public class Treasure : MonoBehaviour
{

    public UnityEvent onCollectTreasure;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Collect()
    {
        onCollectTreasure.Invoke();
        Destroy(this.gameObject);
    }
}
