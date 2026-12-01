using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopPanel : BaseUIPanel
{
    private class ShopItemEntry
    {
        public GameObject prefab;
        public GameObject shopItemObject;
        public Transform slot;
        public Button buyButton;
        public Image buyButtonImage;
        public Color originalButtonColor;
        public int price;
        public bool isPurchased;
    }

    private const int DefaultMaxInventorySlots = 28;

    [Header("UI References")]
    [SerializeField] private Button _closeBtn;
    [SerializeField] private Transform _gridContainer;
    [SerializeField] private Transform _buyBtnContainer;
    [SerializeField] private TextMeshProUGUI _moneyText;

    [Header("Currency & Visual Settings")]
    [SerializeField] private int _initialMoney = 1000;
    [SerializeField] private Color _notEnoughMoneyColor = new Color(0.9f, 0.25f, 0.25f, 1f);
    [SerializeField] private float _purchasedAlpha = 0.4f;

    [Header("Shop Prefabs & Item Database")]
    [SerializeField] private GameObject _slotPrefab;
    [SerializeField] private GameObject _buyBtnPrefab;
    [SerializeField] private ItemPrefabDatabase _itemPrefabDatabase;

    private readonly List<ShopItemEntry> _shopEntries = new List<ShopItemEntry>();
    private int _currentMoney;
    private bool _isInitialized = false;

#if UNITY_EDITOR
    private void OnValidate()
    {
        AutoAssignAssetsInEditor();
    }

    private void AutoAssignAssetsInEditor()
    {
        if (_itemPrefabDatabase == null)
        {
            _itemPrefabDatabase = UnityEditor.AssetDatabase.LoadAssetAtPath<ItemPrefabDatabase>(ItemPrefabDatabase.DefaultAssetPath);
        }
    }
#endif

    private void Awake()
    {
#if UNITY_EDITOR
        AutoAssignAssetsInEditor();
#endif

        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }

        EnsureInitialized();
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        EnsureInitialized();
        RefreshShopUI();
    }

    private void EnsureInitialized()
    {
        if (_isInitialized) return;

        EnsureScrollViewportRaycastable();

        PlayerSaveManager.Load(_initialMoney);
        _currentMoney = PlayerSaveManager.GetMoney(_initialMoney);
        UpdateMoneyText();

        if (_gridContainer == null || _slotPrefab == null || _itemPrefabDatabase == null || _itemPrefabDatabase.Count == 0)
            return;

        // Xóa các ô mẫu đang đặt sẵn trong Grid trước khi sinh động theo ItemPrefabDatabase
        for (int i = _gridContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(_gridContainer.GetChild(i).gameObject);
        }

        if (_buyBtnContainer != null)
        {
            for (int i = _buyBtnContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(_buyBtnContainer.GetChild(i).gameObject);
            }
        }

        List<GameObject> prefabs = _itemPrefabDatabase.itemPrefabs;
        for (int i = 0; i < prefabs.Count; i++)
        {
            GameObject prefab = prefabs[i];
            if (prefab == null) continue;

            bool alreadyPurchased = PlayerSaveManager.IsItemPurchased(prefab.name);

            // 1. Sinh ô ItemShopSlot vào Grid
            GameObject slotObj = Instantiate(_slotPrefab, _gridContainer, false);
            slotObj.name = $"ItemShopSlot_{prefab.name}";
            Transform slot = slotObj.transform;

            // 2. Sinh Item Prefab vào bên trong ItemShopSlot
            GameObject itemObj = Instantiate(prefab, slot, false);
            itemObj.name = prefab.name;

            int price = 0;
            DraggableItem draggable = itemObj.GetComponent<DraggableItem>();
            if (draggable != null)
            {
                if (draggable.ItemInfo != null)
                {
                    price = draggable.ItemInfo.price;
                    ItemTooltipTrigger trigger = itemObj.GetComponent<ItemTooltipTrigger>();
                    if (trigger != null)
                    {
                        trigger.SetItemInfo(draggable.ItemInfo);
                        if (alreadyPurchased)
                            trigger.enabled = false;
                    }
                }
                Destroy(draggable);
            }

            UpdateSlotPriceText(slot, price);

            // 3. Sinh nút BuyBtn
            Button buyBtn = slot.GetComponentInChildren<Button>(true);
            if (buyBtn == null && _buyBtnContainer != null && _buyBtnPrefab != null)
            {
                GameObject btnObj = Instantiate(_buyBtnPrefab, _buyBtnContainer, false);
                btnObj.name = $"BuyBtn_{prefab.name}";
                buyBtn = btnObj.GetComponent<Button>();
            }

            Image buyBtnImg = null;
            Color origColor = Color.white;

            if (buyBtn != null)
            {
                buyBtnImg = buyBtn.GetComponent<Image>();
                if (buyBtnImg != null)
                {
                    origColor = buyBtnImg.color;
                }

                ColorBlock cb = buyBtn.colors;
                cb.disabledColor = Color.white;
                buyBtn.colors = cb;

                if (alreadyPurchased)
                {
                    TextMeshProUGUI btnText = buyBtn.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (btnText != null)
                        btnText.text = "SOLD";
                }

                int index = _shopEntries.Count;
                buyBtn.onClick.AddListener(() => TryBuyItem(index));
            }

            _shopEntries.Add(new ShopItemEntry
            {
                prefab = prefab,
                shopItemObject = itemObj,
                slot = slot,
                buyButton = buyBtn,
                buyButtonImage = buyBtnImg,
                originalButtonColor = origColor,
                price = price,
                isPurchased = alreadyPurchased
            });
        }

        _isInitialized = true;
    }

    private void TryBuyItem(int index)
    {
        if (index < 0 || index >= _shopEntries.Count) return;

        ShopItemEntry entry = _shopEntries[index];
        if (entry.isPurchased || _currentMoney < entry.price)
            return;

        int emptySlotIndex = FindFirstEmptyInventorySlotIndex();
        if (emptySlotIndex < 0)
        {
            Debug.LogWarning("[ShopPanel] Kho đồ (Inventory) đã đầy, không thể mua thêm!");
            return;
        }

        // Trừ tiền, đánh dấu đã mua & lưu vào PlayerSaveManager (EquipmentPanel sẽ tự đồng bộ khi mở lên)
        _currentMoney -= entry.price;
        entry.isPurchased = true;
        PlayerSaveManager.RecordPurchase(entry.prefab.name, entry.price, emptySlotIndex);

        if (entry.buyButton != null)
        {
            TextMeshProUGUI btnText = entry.buyButton.GetComponentInChildren<TextMeshProUGUI>(true);
            if (btnText != null)
                btnText.text = "SOLD";
        }

        if (entry.shopItemObject != null)
        {
            ItemTooltipTrigger tooltipTrigger = entry.shopItemObject.GetComponent<ItemTooltipTrigger>();
            if (tooltipTrigger != null)
                tooltipTrigger.enabled = false;
        }
        if (ItemTooltip.Instance != null)
        {
            ItemTooltip.Instance.Hide();
        }

        RefreshShopUI();
    }

    private int FindFirstEmptyInventorySlotIndex()
    {
        int maxSlots = _itemPrefabDatabase != null && _itemPrefabDatabase.Count > 0
            ? _itemPrefabDatabase.Count
            : DefaultMaxInventorySlots;

        HashSet<int> occupiedIndices = new HashSet<int>();
        if (PlayerSaveManager.Data != null && PlayerSaveManager.Data.inventoryItems != null)
        {
            foreach (var inv in PlayerSaveManager.Data.inventoryItems)
            {
                occupiedIndices.Add(inv.slotIndex);
            }
        }

        for (int i = 0; i < maxSlots; i++)
        {
            if (!occupiedIndices.Contains(i))
            {
                return i;
            }
        }

        return -1;
    }

    public void RefreshShopUI()
    {
        _currentMoney = PlayerSaveManager.GetMoney(_initialMoney);
        UpdateMoneyText();

        foreach (var entry in _shopEntries)
        {
            if (entry.isPurchased)
            {
                if (entry.buyButton != null)
                    entry.buyButton.interactable = false;

                if (entry.buyButtonImage != null)
                    entry.buyButtonImage.color = entry.originalButtonColor;

                SetCanvasGroupAlpha(entry.slot, _purchasedAlpha);
                if (entry.buyButton != null)
                    SetCanvasGroupAlpha(entry.buyButton.transform, _purchasedAlpha);
            }
            else
            {
                SetCanvasGroupAlpha(entry.slot, 1f);
                if (entry.buyButton != null)
                    SetCanvasGroupAlpha(entry.buyButton.transform, 1f);

                bool canAfford = _currentMoney >= entry.price;
                if (entry.buyButton != null)
                    entry.buyButton.interactable = canAfford;

                if (entry.buyButtonImage != null)
                {
                    entry.buyButtonImage.color = canAfford ? entry.originalButtonColor : _notEnoughMoneyColor;
                }
            }
        }
    }

    private void SetCanvasGroupAlpha(Transform target, float alpha)
    {
        if (target == null) return;

        CanvasGroup cg = target.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = target.gameObject.AddComponent<CanvasGroup>();

        cg.alpha = alpha;
    }

    private void EnsureScrollViewportRaycastable()
    {
        ScrollRect scrollRect = GetComponentInChildren<ScrollRect>(true);
        if (scrollRect == null) return;

        RectTransform viewport = scrollRect.viewport != null
            ? scrollRect.viewport
            : scrollRect.GetComponent<RectTransform>();

        if (viewport == null) return;

        Image viewportImg = viewport.GetComponent<Image>();
        if (viewportImg == null)
            viewportImg = viewport.gameObject.AddComponent<Image>();

        viewportImg.enabled = true;
        viewportImg.color = new Color(1f, 1f, 1f, 0f);
        viewportImg.raycastTarget = true;
    }

    private void UpdateMoneyText()
    {
        if (_moneyText != null)
        {
            _moneyText.text = $"{_currentMoney}$";
        }
    }

    private void UpdateSlotPriceText(Transform slot, int price)
    {
        Transform priceTxtTransform = slot.Find("ItemPriceTxt");
        TextMeshProUGUI priceTxt = priceTxtTransform != null
            ? priceTxtTransform.GetComponent<TextMeshProUGUI>()
            : slot.GetComponentInChildren<TextMeshProUGUI>(true);

        if (priceTxt != null)
        {
            priceTxt.text = $"{price}$";
            priceTxt.raycastTarget = false;
            priceTxt.transform.SetAsLastSibling();
        }
    }
}
