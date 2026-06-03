using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedItem = eventData.pointerDrag;
        DraggableItem draggableItem = droppedItem.GetComponent<DraggableItem>();

        if (draggableItem != null)
        {
            // Tìm item có khả năng kéo thả đang tồn tại trong slot này (bỏ qua placeholder Image)
            DraggableItem currentDraggable = GetComponentInChildren<DraggableItem>();

            if (currentDraggable != null)
            {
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
