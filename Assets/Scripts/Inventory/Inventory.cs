using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Inventory : Singleton<Inventory>, ISavedData
{
    [Header("InventoryDataBase")]
    [SerializeField] private InventoryScriptable inventoryDatabase;

    [Header("Slots position")]
    [SerializeField] private List<Button> itemSlots;

    [SerializeField] private Button weaponSlot;

    [Header("Inventory UI")]
    [SerializeField] private InventoryUI inventoryUI;

    [SerializeField] private GameObject itemSlotPref;
    [SerializeField] private GameObject weaponSlotPref;

    private List<GameObject> slots;

    private List<Item> allItems;
    private List<Item> allFilterItems;
   
    public UnityAction<bool> onSelectSlot;
    public UnityAction<bool, string, int, int> onUpdateAmmoCount;
    public UnityAction onAmmoTake;

    public bool IsInventoryUIActive() => inventoryUI.gameObject.activeSelf;

    public void ShowInvetoryUI()
    {
        inventoryUI.gameObject.SetActive(true);
        Messanger.onPlayerInInventory?.Invoke(true);
        Time.timeScale = 0;
    }

    public void HideInvetoryUI()
    {
        inventoryUI.gameObject.SetActive(false);
        Messanger.onPlayerInInventory?.Invoke(false);
        Time.timeScale = 1;
    }

    private void Awake()
    {
        allItems = new List<Item>();
        allFilterItems = new List<Item>();

        slots = new List<GameObject>();

        for (int i = 0; i < inventoryDatabase.ItemDatabase.Count; ++i)
        {
            allItems.Add(new Item(i, inventoryDatabase.ItemDatabase[i]));
        }

        Messanger.OnDeleteItem += RemoveItem;
        Messanger.OnDropItem += DropItem;

        Messanger.onNeedSavedData += SaveData;
        Messanger.onNeedLoadData += LoadData;
    }

    public Item GetItem(int itemID)
    {
        return inventoryDatabase.ItemDatabase.Where(item => item.ID == itemID)
                                             .Select(item => new Item(item.ID, item))
                                             .FirstOrDefault();
    }

    public void AddItem(int itemID, int amount)
    {
        Item itemToAdd = GetItem(itemID);
        itemToAdd.Amount = amount;
        if (itemToAdd.isStackable && CheckItemInventory(itemToAdd.ID))
        {
            int index = GetIndexItemData(itemToAdd.ID);
            allFilterItems[index].Amount += amount;
            if (index < 0 || slots.Count == 0) return;
            slots[index].GetComponent<ItemSlotInfo>().SetItemCount(allFilterItems[index].Amount);
        }
        else
        {
            allFilterItems.Add(itemToAdd);
        }

        if (itemToAdd.itemType == ItemType.WEAPON && weaponSlot.transform.childCount == 0) 
        {
            Messanger.onWeaponEquip(true, itemToAdd.itemObject.name);
        }

        if (itemToAdd.itemType == ItemType.AMMO) 
        {
            onAmmoTake?.Invoke();
        }
    }

    private int GetIndexItemData(int itemID)
    {
        for (int i = 0; i < allFilterItems.Count; ++i)
        {
            if (allFilterItems[i].ID == itemID)
            {
                return i;
            }
        }

        return -1;
    }

    public bool CheckItemInventory(int itemID)
    {
        return allFilterItems.Any(inventoryItem => inventoryItem.ID == itemID);
    }

    public void ShowItems()
    {
        RemoveAllItems();
        GameObject item;
        int index = 0;
        for (int i = 0; i < allFilterItems.Count; ++i)
        {
            if (allFilterItems[i].itemType == ItemType.WEAPON)
            {
                item = Instantiate(weaponSlotPref, weaponSlot.transform);
            }
            else 
            {
                if (index >= itemSlots.Count) break;
                item = Instantiate(itemSlotPref, itemSlots[index].transform);
                ++index;
            }

            ItemSlotInfo slotInfo = item.GetComponent<ItemSlotInfo>();
            slotInfo.slotItem = allFilterItems[i];            
            slotInfo.SetItemCount(slotInfo.slotItem.Amount);
            slotInfo.slotID = i;
            slotInfo.SetItemIcon(allFilterItems[i].itemIcon);
            slots.Add(item);
        }
    }

    private void RemoveAllItems()
    {
        if (slots.Count == 0) return;

        for (int i = 0; i < slots.Count; ++i)
        {
            Destroy(slots[i]);
        }
        slots.Clear();
    }

    public void RemoveItem(int slotID) 
    {
        allFilterItems.RemoveAt(slotID);
        slots.RemoveAt(slotID);
    }

    private void DropItem(Item item, int slotID) 
    {
        if(item.itemType == ItemType.WEAPON)
            Messanger.onWeaponEquip?.Invoke(false, item.itemObject.name);

        Transform playerPos = FindObjectOfType<PlayerStats>().transform;
        GameObject dropItem = Instantiate(item.itemObject, playerPos);
        dropItem.transform.parent = null;

        int index = GetIndexItemData(item.ID);
        Debug.Log(allFilterItems.Count);
        allFilterItems.RemoveAt(index);
        Destroy(slots[slotID]);
        slots.RemoveAt(slotID);
        Debug.Log(allFilterItems.Count);
    }

    public Item GetItemOnInventory(int itemID)
    {
        return allFilterItems.Find(x => x.ID == itemID);
    }

    public void SetItemAmount(int itemID, int amount)
    {
        ItemSlotInfo itemSlotInfo;
        foreach (Item item in allFilterItems)
        {
            if (item.ID == itemID)
            {
                item.Amount = amount;
                if (amount <= 0 && item.itemType == ItemType.AMMO)
                {
                    allFilterItems.Remove(item);
                    int index = slots.FindIndex(x => x.GetComponent<ItemSlotInfo>().slotItem.ID == itemID);
                    if (index >= 0) 
                    {
                        Destroy(slots[index]);
                        slots.RemoveAt(index);
                    }
                }
                break;
            }
        }
    }

    public void SaveData()
    {
        foreach (Item item in allFilterItems)
        {
            DataSaver.Instance.itemOnInventory.Add(new InventoryItems
            {
                ID = item.ID,
                amount = item.Amount
            });
        }
    }

    public void LoadData()
    {
        foreach (InventoryItems item in DataSaver.Instance.itemOnInventory)
        {
            AddItem(itemID: item.ID, amount: item.amount);
        }
    }
}
public class InventoryItem
{
    public Item item;

    public InventoryItem(Item item)
    {
        this.item = item;
    }
}
