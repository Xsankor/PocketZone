using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("Settings info")]
    [SerializeField] private TextMeshProUGUI currentFilterItems;
    [SerializeField] private TextMeshProUGUI selectedItemDescription;

    public UnityAction selectSlot;
    public bool isSelectedSlot = false;
    public bool isInspectItemSlot = false;

    public UnityAction onCloseInventory;

    private void Awake()
    {
        Inventory.Instance.onSelectSlot += SetSelectItem;
    }

    private void OnEnable()
    {
        Inventory.Instance.ShowItems();
    }

    private void SetSelectItem(bool isSelect)
    {
        isSelectedSlot = isSelect;
    }
}
