using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ItemTooltip : MonoBehaviour
{
    public static ItemTooltip Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemTypeText;
    [SerializeField] private TextMeshProUGUI itemDescriptionText;
    [SerializeField] private TextMeshProUGUI itemStatsText;
    [SerializeField] private RectTransform rectTransform;

    private Canvas _canvas;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
            return;
        }

        rectTransform = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();
        Hide();
    }

    private void Start()
    {
        DraggableItem.OnItemDragStart += HandleItemDragStart;
    }

    private void OnDestroy()
    {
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
