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
            if (transform.childCount > 0)
            {
                // Swap: Move the current item in the slot to the dragged item's original parent
                Transform currentItem = transform.GetChild(0);
                DraggableItem currentDraggable = currentItem.GetComponent<DraggableItem>();

                if (currentDraggable != null)
                {
                    currentItem.SetParent(draggableItem.originalParent);
                    currentDraggable.originalParent = draggableItem.originalParent;
                }
            }

            // Set the dragged item's original parent to this slot
            draggableItem.originalParent = transform;
        }
    }
}
