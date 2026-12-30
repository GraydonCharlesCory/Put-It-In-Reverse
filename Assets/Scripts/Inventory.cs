using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public float slotSize;
    public float slotGap;
    
    private int deselectedShade = 0;
    private int selectedSlot = 0;
    private RectTransform canvasTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        canvasTransform = GetComponentInParent<RectTransform>();
        transform.localPosition = new Vector3(0, canvasTransform.rect.height/2 - slotSize/2 - slotGap);
        float leftSide = -(slotSize + slotGap)*(transform.childCount/2);
        for (int i = 0; i < transform.childCount; i++)
        {
            // Debug.Log(transform.GetChild(i).gameObject.name);
            // slots.Add(transform.GetChild(i));
            transform.GetChild(i).transform.localPosition = new Vector3 (leftSide + ((slotSize + slotGap) * i), 0);
            transform.GetChild(i).gameObject.GetComponent<Image>().color = new Color(deselectedShade,deselectedShade,deselectedShade);
        }

        transform.GetChild(selectedSlot).gameObject.GetComponent<Image>().color = new Color(255,255,255);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Item GetSelectedItem()
    {
        switch (transform.GetChild(selectedSlot).gameObject.tag) {
            case "Rope":
                return Item.rope;
            case "Net":
                return Item.net;
            default:
                return Item.other;
        }
    }

    public float GetSelectedItemDeployTime()
    {
        switch (transform.GetChild(selectedSlot).gameObject.tag) {
            case "Rope":
                return 1;
            case "Net":
                return 5;
            default:
                return 1;
        }
    }

    public void IncrementSelectedSlot()
    {
        if (selectedSlot < transform.childCount-1)
        {
            transform.GetChild(selectedSlot).gameObject.GetComponent<Image>().color = new Color(deselectedShade,deselectedShade,deselectedShade);
            selectedSlot++;
            transform.GetChild(selectedSlot).gameObject.GetComponent<Image>().color = new Color(255,255,255);
        }
    }

    public void DecrementSelectedSlot()
    {
        if (selectedSlot > 0)
        {
            transform.GetChild(selectedSlot).gameObject.GetComponent<Image>().color = new Color(deselectedShade,deselectedShade,deselectedShade);
            selectedSlot--;
            transform.GetChild(selectedSlot).gameObject.GetComponent<Image>().color = new Color(255,255,255);
        }
    }
}
