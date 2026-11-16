using UnityEngine;
using UnityEngine.EventSystems;

public class ItemTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _tooltipPrefab;
    private DraggableItem _draggableItem;

    private void Awake()
    {
        _draggableItem = GetComponent<DraggableItem>();
#if UNITY_EDITOR
        if (_tooltipPrefab == null)
        {
            _tooltipPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/ItemTooltipBoard.prefab");
        }
#endif
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Không hiện tooltip khi đang kéo item
        if (eventData.dragging) return;

        if (_draggableItem != null && _draggableItem.ItemInfo != null)
        {
            ItemTooltip tooltip = ItemTooltip.GetOrCreate(_tooltipPrefab, transform);
            if (tooltip != null)
            {
                tooltip.Show(_draggableItem.ItemInfo);
            }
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
