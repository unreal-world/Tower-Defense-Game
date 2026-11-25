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

    [Header("UI References")]
    [SerializeField] private Button _closeBtn;
    [SerializeField] private Transform _gridContainer;
    [SerializeField] private Transform _buyBtnContainer;
    [SerializeField] private Transform _itemZone;
    [SerializeField] private TextMeshProUGUI _moneyText;

    [Header("Currency & Visual Settings")]
    [SerializeField] private int _initialMoney = 1000;
    [SerializeField] private Color _notEnoughMoneyColor = new Color(0.9f, 0.25f, 0.25f, 1f);
    [SerializeField] private float _purchasedAlpha = 0.4f;

    [Header("Shop Prefabs")]
    [SerializeField] private GameObject _slotPrefab;
    [SerializeField] private GameObject _buyBtnPrefab;
    [SerializeField] private List<GameObject> _itemPrefabs = new List<GameObject>();

    private readonly List<ShopItemEntry> _shopEntries = new List<ShopItemEntry>();
    private int _currentMoney;
    private bool _isInitialized = false;

    private void Awake()
    {
        AutoBindReferences();
        EnsureInitialized();
    }

    private void Start()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }

        EnsureInitialized();
        RefreshShopUI();
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        EnsureInitialized();
        RefreshShopUI();
    }

    private void AutoBindReferences()
    {
        if (_gridContainer == null)
        {
            Transform itemGrid = FindDeepChild(transform, "ItemImg_GridLayoutGroup");
            if (itemGrid != null)
                _gridContainer = itemGrid;
        }

        if (_buyBtnContainer == null)
        {
            Transform btnGrid = FindDeepChild(transform, "BuyBtn_GridLayoutGroup");
            if (btnGrid != null)
                _buyBtnContainer = btnGrid;
        }

        if (_moneyText == null)
        {
            GameObject moneyObj = GameObject.Find("MoneyTxt");
            if (moneyObj != null)
                _moneyText = moneyObj.GetComponent<TextMeshProUGUI>();
        }

        if (_itemZone == null)
        {
            EquipmentPanel equipPanel = FindObjectOfType<EquipmentPanel>(true);
            if (equipPanel != null)
            {
                Transform zone = FindDeepChild(equipPanel.transform, "ItemZone");
                _itemZone = zone != null ? zone : equipPanel.transform;
            }
        }

#if UNITY_EDITOR
        if (_slotPrefab == null)
            _slotPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/ItemShopSlot.prefab");

        if (_buyBtnPrefab == null)
            _buyBtnPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/BuyBtn.prefab");
#endif
    }

    private void EnsureInitialized()
    {
        if (_isInitialized) return;

        // Đảm bảo EquipmentPanel đã khôi phục xong các trang bị từ dữ liệu lưu trước
        EquipmentPanel equipPanel = FindObjectOfType<EquipmentPanel>(true);
        if (equipPanel != null)
        {
            equipPanel.EnsureItemsLoadedFromSave();
        }

        // Nạp số tiền đã lưu (nếu lần đầu chơi sẽ khởi tạo bằng _initialMoney = 1000)
        PlayerSaveManager.Load(_initialMoney);
        _currentMoney = PlayerSaveManager.GetMoney(_initialMoney);
        UpdateMoneyText();

        if (_gridContainer == null || _slotPrefab == null || _itemPrefabs == null || _itemPrefabs.Count == 0)
            return;

        // Xóa các ô mẫu đang đặt sẵn trong Grid trên Scene trước khi sinh động theo danh sách _itemPrefabs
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

        for (int i = 0; i < _itemPrefabs.Count; i++)
        {
            GameObject prefab = _itemPrefabs[i];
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

        InventorySlot emptySlot = FindFirstEmptyInventorySlot(out int emptySlotIndex);
        if (emptySlot == null)
        {
            Debug.LogWarning("[ShopPanel] Kho đồ (Inventory) đã đầy, không thể mua thêm!");
            return;
        }

        // 1. Trừ tiền, đánh dấu đã mua & lưu dữ liệu bền vững
        _currentMoney -= entry.price;
        entry.isPurchased = true;
        PlayerSaveManager.RecordPurchase(entry.prefab.name, entry.price, emptySlotIndex);

        // Đổi chữ nút Buy thành SOLD
        if (entry.buyButton != null)
        {
            TextMeshProUGUI btnText = entry.buyButton.GetComponentInChildren<TextMeshProUGUI>(true);
            if (btnText != null)
                btnText.text = "SOLD";
        }

        // Vô hiệu hóa Tooltip trên item đã mua ở kệ Shop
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

        // 2. Sinh item vào ô trống trong EquipmentPanel
        GameObject purchasedItem = Instantiate(entry.prefab, emptySlot.transform, false);
        purchasedItem.name = entry.prefab.name;

        DraggableItem draggable = purchasedItem.GetComponent<DraggableItem>();
        if (draggable != null)
        {
            draggable.enabled = true;
            draggable.originalParent = emptySlot.transform;
        }

        // 3. Cập nhật lại tiền và trạng thái tất cả các nút/item trong Shop
        RefreshShopUI();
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

    private InventorySlot FindFirstEmptyInventorySlot(out int slotIndex)
    {
        slotIndex = -1;
        if (_itemZone == null)
            AutoBindReferences();

        EquipmentPanel equipPanel = FindObjectOfType<EquipmentPanel>(true);
        if (equipPanel != null)
        {
            equipPanel.EnsureItemsLoadedFromSave();
        }

        InventorySlot[] slots = _itemZone != null
            ? _itemZone.GetComponentsInChildren<InventorySlot>(true)
            : FindObjectsOfType<InventorySlot>(true);

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].GetComponentInChildren<DraggableItem>(true) == null)
            {
                slotIndex = i;
                return slots[i];
            }
        }
        return null;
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

    private Transform FindDeepChild(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
                return child;

            Transform found = FindDeepChild(child, childName);
            if (found != null)
                return found;
        }
        return null;
    }
}
