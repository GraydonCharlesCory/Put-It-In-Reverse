using System;
using Unity.Mathematics;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    bool paused = false;
    float targetY;
    float interpTime;
    public float interpMax;
    private RectTransform canvasTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasTransform = GetComponentInParent<RectTransform>();
        targetY = canvasTransform.rect.height;
        transform.localPosition = new Vector3(0, targetY);
    }

    // Update is called once per frame
    void Update()
    {
        if(interpTime < interpMax)
        {
            if(math.abs(transform.localPosition.y - targetY) < 1) transform.localPosition = new Vector3(0,targetY);
            transform.localPosition = new Vector3(0, math.lerp(transform.localPosition.y, targetY, interpTime/interpMax));
            interpTime += Time.deltaTime;
            // Mathf.SmoothStep(0,1,)
        }
        
    }

    public void TriggerPause()
    {
        if(paused)Unpause();
        else Pause();
    }

    public void Pause()
    {
        paused = true;
        Time.timeScale = 0;
        targetY = 0;
        interpTime = 0;
        // transform.localPosition = new Vector3(0, 0);
    }

    public void Unpause()
    {
        paused = false;
        Time.timeScale = 1;
        targetY = canvasTransform.rect.height;
        interpTime = 0;
        // transform.localPosition = new Vector3(0, canvasTransform.rect.height);
    }
}
