using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupItem : MonoBehaviour, ISavedData
{
    public string originPrefName;
    public enum DisableType { NONE, DESTROY, DISABLE }
    public DisableType disableType = DisableType.NONE;

    public int interactSaveItemID;
    public int InventoryID;
    [SerializeField] private int amount = 1;
    public int Amount { get => amount; }

    private void Awake()
    {
        StartListenMessages();
    }

    private void OnDestroy()
    {
        StopListenMessages();
    }

    private void OnDisable()
    {
        StopListenMessages();
    }

    public void UseObject()
    {
        if (disableType == DisableType.DISABLE)
        {
            gameObject.SetActive(false);
        }
        else if (disableType == DisableType.DESTROY)
        {
            Destroy(gameObject); // test
        }
    }

    public void SaveData()
    {
        ItemSaveData item = new ItemSaveData
        {
            interactiveItemID = interactSaveItemID,
            inventoryID = InventoryID,
            position = transform.localPosition,
            rotation = transform.eulerAngles
        };

        DataSaver.Instance.itemOnMapList.Add(item);
    }

    public void LoadData()
    {
        ItemSaveData item = DataSaver.Instance.itemOnMapList.Find(x => x.interactiveItemID == interactSaveItemID && 
                                                                       x.position == gameObject.transform.localPosition);
        if (item == null)
        {
            gameObject.SetActive(false);
        }
        else 
        {
            interactSaveItemID = item.interactiveItemID;
            transform.localPosition = item.position;
            DataSaver.Instance.itemOnMapList.Remove(item);
        }
    }

    private void StopListenMessages() 
    {
        Messanger.onNeedLoadData -= LoadData;
        Messanger.onNeedSavedData -= SaveData;
    }

    private void StartListenMessages() 
    {
        Messanger.onNeedLoadData += LoadData;
        Messanger.onNeedSavedData += SaveData;
    }
}
