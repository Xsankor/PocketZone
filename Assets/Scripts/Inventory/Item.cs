using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Item
{
    public int ID { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int Amount { get; set; }
    public ItemType itemType { get; set; }
    public Sprite itemIcon { get; set; }
    public GameObject itemObject { get; set; }

    public bool isStackable;
    public bool isUsable;
    public bool isReloaded;

    public int maxStackItemCount { get; set; }
    public int useSwitchID { get; set; }
    public float healAmount { get; set; }

    public Item()
    {
        ID = 0;
    }

    public Item(int itemID, InventoryScriptable.ItemMapper itemMapper)
    {
        ID = itemID;
        Title = itemMapper.Title;
        Description = itemMapper.Description;
        itemType = itemMapper.itemType;
        itemIcon = itemMapper.itemIcon;
        itemObject = itemMapper.itemObject;

        isStackable = itemMapper.itemToggles.isStackable;
        isUsable = itemMapper.itemToggles.isUsable;
        isReloaded = itemMapper.itemToggles.isReloaded;

        maxStackItemCount = itemMapper.itemSettings.maxStackItemCount;
        healAmount = itemMapper.itemSettings.healAmount;
    }
}
