using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

public class PlayerPickUp : MonoBehaviour
{
    private Inventory inventory;

    private void Start()
    {
        if (Inventory.Instance == null) return;
        inventory = Inventory.Instance;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Items"))
        {
            PickupItem temp = collision.GetComponent<PickupItem>();
            TakeItem(temp);
        }
    }

    private void TakeItem(PickupItem pickupItem)
    {
        Item item = new Item();
        item = inventory.GetItem(pickupItem.InventoryID);
        if (inventory.CheckItemInventory(pickupItem.InventoryID))
        {
            inventory.AddItem(pickupItem.InventoryID, pickupItem.Amount);
        }
        else
        {
            if (item != null)
            {
                inventory.AddItem(pickupItem.InventoryID, pickupItem.Amount);
            }
        }

        pickupItem.UseObject();
    }
}
