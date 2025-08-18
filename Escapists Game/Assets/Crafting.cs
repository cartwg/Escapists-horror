using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Crafting : MonoBehaviour
{
    private List<string> craftingList = new List<string>();
    public List<string> recipeList = new List<string>();
    public List<Item> resultsList = new List<Item>();
    private List<string> sortedList = new List<string>();
    public InventorySlot[] craftingSlots;
    public InventorySlot resultsSlot;
    public GameObject inventoryItemPrefab;

    // Add item to the inventory
    public void AddItem(string itemName)
    {
        craftingList.Add(itemName);
        foreach(string i in craftingList)
        {
            Debug.Log(i);
        }
    }

    // Remove item from the inventory
    public bool RemoveItem(string itemName)
    {
        if (craftingList.Contains(itemName))
        {
            craftingList.Remove(itemName);
            foreach(string i in craftingList)
            {
                Debug.Log(i);
            }
            return true;
        }
        else
        {
            Debug.Log($"{itemName} not found in inventory.");
            return false;
        }
    }
    public void Craft()
    {
        craftingList.Sort();
        string craftingCombined = string.Join(",", craftingList.ToArray());
        foreach(string i in recipeList) //possible recipes
        {
            if (craftingCombined == i)
            {
                FinishCraft(resultsList[recipeList.IndexOf(i)]);
                craftingList.Clear();
                break;
            }
        }
    }
    void FinishCraft(Item item)
    {
        GameObject newItemGo = Instantiate(inventoryItemPrefab, resultsSlot.transform);
        InventoryItem inventoryItem = newItemGo.GetComponent<InventoryItem>();
        inventoryItem.InitialiseItem(item);
        foreach (InventorySlot i in craftingSlots)
        {
            Destroy(i.transform.GetChild(0).gameObject);
        }

    }
    public void toggleActive()
    {
        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }
}
