using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler 
{
    public Item item;
    public GameObject CraftingScreen;
    public Crafting crafting;


    [Header ("UI")]
    public Image image;

    [HideInInspector] public Transform parentAfterDrag;

    void Start()
    {
        CraftingScreen = GameObject.FindWithTag("CraftingScreen");
       crafting = CraftingScreen.GetComponent<Crafting>();
    }

    public void InitialiseItem(Item newItem){
        item = newItem;
        image.sprite = newItem.image;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (transform.parent != null && transform.parent.tag == "Crafting")
        {
            crafting.RemoveItem(item.itemName);
        }
        image.raycastTarget = false;
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
    }

    // Update is called once per frame
    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        image.raycastTarget = true;
        transform.SetParent(parentAfterDrag);
        if (transform.parent != null && transform.parent.tag == "Crafting")
        {
            crafting.AddItem(item.itemName);
        }
    }
}
