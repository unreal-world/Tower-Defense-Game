using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class EquipSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private ItemType slotType;
    [SerializeField] private Color highlightColor = Color.green;
    
    public ItemType SlotType => slotType;

    private Image slotImage;
    private Color originalColor;

    private void Awake()
    {
        slotImage = GetComponent<Image>();
        if (slotImage != null)
        {
            originalColor = slotImage.color;
        }
    }

    private void OnEnable()
    {
        DraggableItem.OnItemDragStart += HandleItemDragStart;
        DraggableItem.OnItemDragEnd += HandleItemDragEnd;
    }

    private void OnDisable()
    {
        DraggableItem.OnItemDragStart -= HandleItemDragStart;
        DraggableItem.OnItemDragEnd -= HandleItemDragEnd;
        // Khôi phục màu gốc khi bị disable để tránh lỗi giữ màu highlight
        if (slotImage != null)
        {
            slotImage.color = originalColor;
        }
    }

    private void HandleItemDragStart(ItemType draggedItemType)
    {
        if (draggedItemType == slotType && slotImage != null)
        {
            slotImage.color = highlightColor;
        }
    }

    private void HandleItemDragEnd()
    {
        if (slotImage != null)
        {
            slotImage.color = originalColor;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        if (droppedItem == null) return;

        DraggableItem draggableItem = droppedItem.GetComponent<DraggableItem>();

        if (draggableItem != null)
        {
            // Kiểm tra xem item được kéo có khớp với loại của EquipSlot hay không
            if (draggableItem.ItemType != slotType)
            {
                return; // Không nhận item khác loại
            }

            // Tìm item đang tồn tại trong slot này
            DraggableItem currentDraggable = GetComponentInChildren<DraggableItem>();

            if (currentDraggable != null)
            {
                // Kiểm tra xem item hiện tại có khớp với slot nguồn (nếu slot nguồn là EquipSlot) hay không
                EquipSlot sourceEquipSlot = draggableItem.originalParent.GetComponent<EquipSlot>();
                if (sourceEquipSlot != null && currentDraggable.ItemType != sourceEquipSlot.SlotType)
                {
                    return; // Không cho phép swap nếu item hiện tại không tương thích với slot cũ
                }

                // Swap: Di chuyển item hiện tại sang parent cũ của item đang được kéo
                Transform currentItem = currentDraggable.transform;
                currentItem.SetParent(draggableItem.originalParent);
                currentDraggable.originalParent = draggableItem.originalParent;
                currentItem.localPosition = Vector3.zero; // Snap item bị swap về tâm slot mới
            }

            // Set parent gốc của item đang kéo về slot này
            draggableItem.originalParent = transform;
        }
    }
}
