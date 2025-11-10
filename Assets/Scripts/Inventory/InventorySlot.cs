using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class InventorySlot : MonoBehaviour, IDropHandler
{
    private Button slotBtn;
    private void Awake()
    {
        slotBtn = GetComponent<Button>();
        slotBtn.onClick.AddListener(() => SelectSlot());
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (transform.childCount > 0) return;
        GameObject dropped = eventData.pointerDrag;
        ItemSlotInfo draggableItem = dropped.GetComponent<ItemSlotInfo>();
        draggableItem.SetParrentAfterDrag(transform);
    }

    public void SelectSlot() 
    {
        if (transform.childCount == 0) return;
        transform.GetChild(0).GetComponent<ItemSlotInfo>().ShowHideDeleteBtn();
    }
}
