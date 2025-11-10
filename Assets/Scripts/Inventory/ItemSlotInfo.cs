using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ItemSlotInfo : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemCount;
    [SerializeField] private Transform parentAfterDrag;
    [SerializeField] private Button deleteBtn;

    [SerializeField] private bool isCanDrag = true;

    public Inventory inventory;
    public Item slotItem = null;
    public InventoryItemData itemData;

    public int slotID;

    public int itemSlotIndex { get; set; }
    public string itemSlotDescription { get; set; }

    public void SetItemIcon(Sprite icon)
    {
        itemIcon.sprite = icon;
    }

    public void SetItemCount(int count)
    {
        if (count >= 2)
        {
            itemCount.gameObject.SetActive(true);
            itemCount.text = count.ToString();
        }
        else 
        {
            itemCount.gameObject.SetActive(false);
        }
    }

    public bool CheckSlotEmpty()
    {
        return slotItem == null;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!isCanDrag) return;

        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsFirstSibling();
        if (deleteBtn.gameObject.activeSelf)
            ShowHideDeleteBtn();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isCanDrag) return;

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 pos;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
        transform.parent as RectTransform,
        eventData.position,
        eventData.pressEventCamera,
        out pos))
        {
            (transform as RectTransform).localPosition = pos;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isCanDrag) return;

        transform.SetParent(parentAfterDrag);
        transform.position = parentAfterDrag.position;
    }

    public void SetParrentAfterDrag(Transform parrent) 
    {
        parentAfterDrag = parrent;
    }

    public void DeleteItem()
    {
        Messanger.OnDeleteItem?.Invoke(slotID);
        Destroy(gameObject);
    }

    public void DropItem() 
    {        
        Messanger.OnDropItem?.Invoke(slotItem, slotID);
    }

    public void ShowHideDeleteBtn() 
    {
        deleteBtn.gameObject.SetActive(!deleteBtn.gameObject.activeSelf);
    }
}
