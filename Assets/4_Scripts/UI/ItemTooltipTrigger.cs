using UnityEngine;
using UnityEngine.EventSystems;

public class ItemTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _tooltipPrefab;
    private DraggableItem _draggableItem;
    private ItemInfo _cachedItemInfo;

    private ItemInfo TargetItemInfo => _cachedItemInfo != null
        ? _cachedItemInfo
        : (_draggableItem != null ? _draggableItem.ItemInfo : null);

    private void Awake()
    {
        _draggableItem = GetComponent<DraggableItem>();
        if (_draggableItem != null)
        {
            _cachedItemInfo = _draggableItem.ItemInfo;
        }
#if UNITY_EDITOR
        if (_tooltipPrefab == null)
        {
            _tooltipPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/UI/ItemTooltipBoard.prefab");
        }
#endif
    }

    public void SetItemInfo(ItemInfo info)
    {
        _cachedItemInfo = info;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.dragging) return;

        ItemInfo info = TargetItemInfo;
        if (info != null)
        {
            ItemTooltip tooltip = ItemTooltip.GetOrCreate(_tooltipPrefab, transform);
            if (tooltip != null)
            {
                tooltip.Show(info);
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
        if (ItemTooltip.Instance != null)
        {
            ItemTooltip.Instance.Hide();
        }
    }
}
