using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private ItemType itemType;
    [SerializeField] private Image image;

    [Header("Item Database & Index")]
    [SerializeField] private ItemDatabase _database;
    [SerializeField] private int _itemIndex = 0;

    public ItemType ItemType => itemType;

    public ItemInfo ItemInfo => _database != null ? _database.GetItemInfo(_itemIndex) : null;

    public static event System.Action<ItemType> OnItemDragStart;
    public static event System.Action OnItemDragEnd;

    [HideInInspector] public Transform originalParent;

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
        OnItemDragStart?.Invoke(itemType);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(originalParent, false);
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
        }
        transform.localPosition = Vector3.zero; // Snap về tâm của slot mới/cũ
        image.raycastTarget = true;
        OnItemDragEnd?.Invoke();
    }
}