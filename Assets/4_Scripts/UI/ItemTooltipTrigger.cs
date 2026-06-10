using UnityEngine;
using UnityEngine.EventSystems;

public class ItemTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private DraggableItem _draggableItem;

    private void Awake()
    {
        _draggableItem = GetComponent<DraggableItem>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Không hiện tooltip khi đang kéo item
        if (eventData.dragging) return;

        if (_draggableItem != null && _draggableItem.ItemInfo != null && ItemTooltip.Instance != null)
        {
            ItemTooltip.Instance.Show(_draggableItem.ItemInfo);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (ItemTooltip.Instance != null)
        {
            ItemTooltip.Instance.Hide();
        }
    }

    private void OnDisable()
    {
        // Ẩn tooltip nếu item bị disable/deactive đột ngột
        if (ItemTooltip.Instance != null)
        {
            ItemTooltip.Instance.Hide();
        }
    }
}
