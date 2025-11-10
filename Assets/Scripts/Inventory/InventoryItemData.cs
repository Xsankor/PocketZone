using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using UnityEngine;

public class InventoryItemData : MonoBehaviour
{
    private Inventory inventory;
    public Item item;
    public CustomItemData customData = new CustomItemData();

    [ReadOnly]
    public int itemID;

    [ReadOnly]
    public int slotID;

    public string itemTitle;
    public int itemAmount;

    public TextMeshProUGUI textAmount;

    private void Start()
    {
        inventory = Inventory.Instance;
    }

    public void SetupSlot()
    {
        if (item.Amount > 1)
        {
            textAmount.text = itemAmount.ToString();
        }
        else
        {
            textAmount.text = string.Empty;
        }

        itemTitle = item.Title;
        itemID = item.ID;
    }
}

public class CustomItemData
{
    public Dictionary<string, string> dataDictionary;
    public bool canUse;

    public CustomItemData()
    {
        dataDictionary = new Dictionary<string, string>();
        canUse = true;
    }

    public CustomItemData(Dictionary<string, string> dataDictionary)
    {
        this.dataDictionary = dataDictionary;
        canUse = true;
    }

    public bool Exist(string key)
    {
        return dataDictionary.ContainsKey(key);
    }

    public string Get(string key)
    {
        if (Exist(key))
        {
            return dataDictionary[key];
        }

        return default;
    }
}
