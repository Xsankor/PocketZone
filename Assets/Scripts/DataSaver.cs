using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class ItemSaveData 
{
    public int interactiveItemID;
    public int inventoryID;
    public Vector3 position;
    public Vector3 rotation;
}

[Serializable]
public class InventoryItems
{
    public int ID;
    public int amount;
}

[Serializable]
public class Player
{
    public float playerHP;
}

[Serializable]
public class WeaponData
{
    public int ID;
    public int bulletsInMag;
}

public class SerializationWrapper<T, K, W>
{
    public Player playerStats;
    public List<T> inventoryItems;
    public List<K> items;
    public List<W> playerWeapons;
    public SerializationWrapper(Player playerStats, List<T> inventoryItems, List<K> items, List<W> playerWeapons) 
    {
        this.playerStats = playerStats;
        this.items = items; 
        this.inventoryItems = inventoryItems;
        this.playerWeapons = playerWeapons;
    }
}

public class DataSaver : Singleton<DataSaver>, ISavedData
{
    public List<ItemSaveData> itemOnMapList;
    public List<InventoryItems> itemOnInventory;
    public List<WeaponData> weapons;
    public Player playerStats;

    private void Start()
    {
        itemOnMapList = new List<ItemSaveData>();
        itemOnInventory = new List<InventoryItems>();
        weapons = new List<WeaponData>();
        LoadData();
    }

    public void LoadData() 
    {      
        string filePath = $"{Application.persistentDataPath}/_SaveData.json";
        if (!File.Exists(filePath)) return;

        string json = File.ReadAllText(filePath);
        SerializationWrapper<InventoryItems, ItemSaveData, WeaponData> wrapper = JsonUtility.FromJson<SerializationWrapper<InventoryItems, ItemSaveData, WeaponData>>(json);

        playerStats = wrapper.playerStats;
        itemOnMapList = wrapper.items;
        itemOnInventory = wrapper.inventoryItems;
        weapons = wrapper.playerWeapons;

        Messanger.onNeedLoadData();

        SpawnNewItems();
        
        Counter.Instance.StartCount();

        Debug.Log("Data is loaded!");
    }

    private void SpawnNewItems() 
    {
        foreach (ItemSaveData itemSaveData in itemOnMapList) 
        {
            Item item = Inventory.Instance.GetItem(itemSaveData.inventoryID);
            GameObject newItem = Instantiate(item.itemObject, itemSaveData.position, Quaternion.identity);
            newItem.GetComponent<PickupItem>().interactSaveItemID = itemSaveData.interactiveItemID;
            newItem.transform.parent = null;
        }
        itemOnMapList.Clear();
    }

    public void SaveData() 
    {
        itemOnInventory.Clear();
        itemOnMapList.Clear();
        weapons.Clear();

        Messanger.onNeedSavedData();

        string filePath = $"{Application.persistentDataPath}/_SaveData.json";
        string json = JsonUtility.ToJson(
            new SerializationWrapper<InventoryItems, ItemSaveData, WeaponData>(playerStats: playerStats, 
                                                                           items: itemOnMapList,
                                                                           inventoryItems: itemOnInventory,
                                                                           playerWeapons: weapons
                                                                        ), true);
        File.WriteAllText(filePath, json);
        Debug.Log("Data is saved!");
    }

    private void OnApplicationQuit()
    {
        SaveData();
    }
}

