using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemoScript : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public Item[] itemsToPickup;

    public void PickupItem(int id){
        bool result = inventoryManager.AddItem(itemsToPickup[id]);
        if (result){
            Debug.Log("Successfully Added");
        }
        else{
            Debug.Log("Inventory full");
        }
    }
    public void GetSelecteditem()
    {
        Item recievedItem = inventoryManager.GetSelectedItem();
        Debug.Log(recievedItem.type);
    }

}
