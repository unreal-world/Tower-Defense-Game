using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ItemTooltip : MonoBehaviour
{
    private static ItemTooltip _instance;
    public static ItemTooltip Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<ItemTooltip>(true);
                if (_instance != null)
                {
                    _instance.InitializeIfNeeded();
                }
            }
            return _instance;
        }
    }

    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemTypeText;
    [SerializeField] private TextMeshProUGUI itemDescriptionText;
    [SerializeField] private TextMeshProUGUI itemStatsText;

    private RectTransform rectTransform;

    private Canvas _canvas;
    private bool _isInitialized = false;

    public static ItemTooltip GetOrCreate(GameObject tooltipPrefab, Transform requester)
    {
        if (Instance != null)
            return _instance;

        if (tooltipPrefab == null)
            return null;

        Canvas canvas = requester != null ? requester.GetComponentInParent<Canvas>() : null;
        if (canvas == null)
            canvas = FindObjectOfType<Canvas>();

        if (canvas == null)
            return null;

        Canvas rootCanvas = canvas.rootCanvas != null ? canvas.rootCanvas : canvas;
        GameObject obj = Instantiate(tooltipPrefab, rootCanvas.transform, false);
        obj.name = tooltipPrefab.name;

        _instance = obj.GetComponent<ItemTooltip>();
        if (_instance != null)
        {
            _instance.InitializeIfNeeded();
        }
        return _instance;
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        InitializeIfNeeded();
        Hide();
    }

    private void InitializeIfNeeded()
    {
        if (_isInitialized) return;
        _isInitialized = true;

        rectTransform = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();

        Graphic[] graphics = GetComponentsInChildren<Graphic>(true);
        foreach (var g in graphics)
        {
            g.raycastTarget = false;
        }

        DraggableItem.OnItemDragStart -= HandleItemDragStart;
        DraggableItem.OnItemDragStart += HandleItemDragStart;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
        DraggableItem.OnItemDragStart -= HandleItemDragStart;
    }

    private void Update()
    {
        if (gameObject.activeSelf)
        {
            FollowMouse();
        }
    }

    public void Show(ItemInfo itemInfo)
    {
        if (itemInfo == null) return;

        InitializeIfNeeded();
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
        itemNameText.text = itemInfo.itemName;
        itemTypeText.text = itemInfo.itemType.ToString();
        itemDescriptionText.text = itemInfo.description;

        // Tự động tạo dòng thông số stats
        itemStatsText.text = GetStatsText(itemInfo);

        // Force cập nhật layout để kích thước Tooltip co giãn chính xác ngay lập tức
        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        FollowMouse();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void HandleItemDragStart(ItemType type)
    {
        Hide();
    }

    private void FollowMouse()
    {
        if (_canvas == null)
            _canvas = GetComponentInParent<Canvas>();
        if (_canvas == null || rectTransform == null)
            return;

        Vector2 mousePosition = Input.mousePosition;
        Vector2 localPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvas.transform as RectTransform,
            mousePosition,
            _canvas.worldCamera,
            out localPoint
        );

        // Offset nhỏ để tránh che khuất con trỏ chuột
        localPoint += new Vector2(15f, -15f);

        // Giữ Tooltip nằm trong màn hình (Clamping) để không bị tràn viền
        float minX = -(_canvas.transform as RectTransform).rect.width / 2 + rectTransform.rect.width / 2;
        float maxX = (_canvas.transform as RectTransform).rect.width / 2 - rectTransform.rect.width / 2;
        float minY = -(_canvas.transform as RectTransform).rect.height / 2 + rectTransform.rect.height / 2;
        float maxY = (_canvas.transform as RectTransform).rect.height / 2 - rectTransform.rect.height / 2;

        localPoint.x = Mathf.Clamp(localPoint.x, minX, maxX);
        localPoint.y = Mathf.Clamp(localPoint.y, minY, maxY);

        rectTransform.anchoredPosition = localPoint;
    }

    private string GetStatsText(ItemInfo itemInfo)
    {
        if (itemInfo is WeaponInfo weapon)
        {
            return $"Damage: <color=#FF6B6B>{weapon.minDamage} - {weapon.maxDamage}</color>\nAttack Speed: <color=#4DFF4D>+{weapon.attackSpeed}</color>";
        }
        if (itemInfo is ShieldInfo shield)
        {
            return $"Physical Resistance: <color=#4DA6FF>+{shield.physicalResistance}%</color>";
        }
        if (itemInfo is RingInfo ring)
        {
            return $"Crit Rate: <color=#FFD700>+{ring.critRate}%</color>";
        }
        if (itemInfo is HelmetInfo helmet)
        {
            return $"Max Health: <color=#FF4D4D>+{helmet.maxHealth}</color>";
        }
        if (itemInfo is ArmorInfo armor)
        {
            return $"Magic Resistance: <color=#DA70D6>+{armor.magicResistance}%</color>";
        }
        if (itemInfo is BootsInfo boots)
        {
            return $"Move Speed: <color=#FF8C00>+{boots.moveSpeed}</color>";
        }
        if (itemInfo is AmuletInfo amulet)
        {
            return $"Crit Damage: <color=#FF4500>+{amulet.critDamage}%</color>";
        }
        return string.Empty;
    }
}
