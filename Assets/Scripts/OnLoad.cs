using UnityEngine;
using UnityEngine.Events;

public class OnLoad : MonoBehaviour
{
    public UnityEvent OnLoad;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnLoad.Invoke();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
