using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentPanel : BaseUIPanel
{
    [Header("UI References")]
    [SerializeField] private Button _closeBtn;
    [SerializeField] private HeroStatsUI _heroStatsUI;
    [SerializeField] private Transform _itemZone;
    [SerializeField] private Transform _slotContainer;

    [Header("Inventory Slot & Item Database")]
    [SerializeField] private GameObject _inventorySlotPrefab;
    [SerializeField] private ItemPrefabDatabase _itemPrefabDatabase;
    [SerializeField] private int _slotCount = 28;

    public ItemPrefabDatabase ItemPrefabDatabase => _itemPrefabDatabase;

    private readonly List<InventorySlot> _inventorySlots = new List<InventorySlot>();
    private bool _slotsInitialized = false;

#if UNITY_EDITOR
    private void OnValidate()
    {
        AutoAssignAssetsInEditor();
    }

    private void AutoAssignAssetsInEditor()
    {
        if (_inventorySlotPrefab == null)
        {
            _inventorySlotPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/UI/InventorySlot.prefab");
        }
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

        EnsureSlotsInitialized();
    }

    private void OnEnable()
    {
        DraggableItem.OnItemDragEnd += RefreshEquipmentStats;
        EnsureSlotsInitialized();
        SyncItemsFromSave();
        UpdateHeroStatsFromEquipment();
    }

    private void OnDisable()
    {
        DraggableItem.OnItemDragEnd -= RefreshEquipmentStats;
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        EnsureSlotsInitialized();
        SyncItemsFromSave();
        UpdateHeroStatsFromEquipment();
    }

    private void EnsureSlotsInitialized()
    {
        if (_slotsInitialized) return;
        if (_itemZone == null || _inventorySlotPrefab == null) return;

        if (_slotContainer == null)
        {
            GridLayoutGroup grid = _itemZone.GetComponentInChildren<GridLayoutGroup>(true);
            _slotContainer = grid != null ? grid.transform : _itemZone;
        }

        EnsureItemZoneScrollable();

        for (int i = _slotContainer.childCount - 1; i >= 0; i--)
        {
            GameObject child = _slotContainer.GetChild(i).gameObject;
            child.transform.SetParent(null);
            Destroy(child);
        }

        _inventorySlots.Clear();

        int totalSlots = _slotCount > 0 ? _slotCount : (_itemPrefabDatabase != null ? _itemPrefabDatabase.Count : 0);
        for (int i = 0; i < totalSlots; i++)
        {
            GameObject slotObj = Instantiate(_inventorySlotPrefab, _slotContainer, false);
            slotObj.name = $"InventorySlot_{i}";

            InventorySlot slot = slotObj.GetComponent<InventorySlot>();
            if (slot == null)
                slot = slotObj.AddComponent<InventorySlot>();

            _inventorySlots.Add(slot);
        }

        _slotsInitialized = true;
    }

    private void EnsureItemZoneScrollable()
    {
        if (_itemZone == null || _slotContainer == null || _slotContainer == _itemZone)
            return;

        RectTransform viewportRect = _itemZone as RectTransform;
        RectTransform contentRect = _slotContainer as RectTransform;
        if (viewportRect == null || contentRect == null)
            return;

        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(0f, contentRect.sizeDelta.y);

        ContentSizeFitter fitter = contentRect.GetComponent<ContentSizeFitter>();
        if (fitter == null)
            fitter = contentRect.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Image viewportImg = viewportRect.GetComponent<Image>();
        if (viewportImg == null)
            viewportImg = viewportRect.gameObject.AddComponent<Image>();
        viewportImg.enabled = true;
        viewportImg.color = new Color(1f, 1f, 1f, 0f);
        viewportImg.raycastTarget = true;

        if (viewportRect.GetComponent<RectMask2D>() == null)
            viewportRect.gameObject.AddComponent<RectMask2D>();

        ScrollRect scrollRect = viewportRect.GetComponent<ScrollRect>();
        if (scrollRect == null)
            scrollRect = viewportRect.gameObject.AddComponent<ScrollRect>();

        scrollRect.viewport = viewportRect;
        scrollRect.content = contentRect;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = 50f;
    }

    public void SyncItemsFromSave()
    {
        EnsureSlotsInitialized();

        if (_inventorySlots.Count == 0 || _itemPrefabDatabase == null)
            return;

        EquipSlot[] equipSlots = GetComponentsInChildren<EquipSlot>(true);
        PlayerSaveData saveData = PlayerSaveManager.Data;

        // 1. Khôi phục các item nằm trong túi đồ (InventorySlot)
        foreach (var savedInv in saveData.inventoryItems)
        {
            if (savedInv.slotIndex < 0 || savedInv.slotIndex >= _inventorySlots.Count)
                continue;

            InventorySlot targetSlot = _inventorySlots[savedInv.slotIndex];
            if (targetSlot == null || targetSlot.GetComponentInChildren<DraggableItem>(true) != null)
                continue;

            GameObject prefab = _itemPrefabDatabase.GetPrefabByName(savedInv.itemPrefabName);
            if (prefab != null)
            {
                SpawnItemIntoSlot(prefab, targetSlot.transform);
            }
        }

        // 2. Khôi phục các item đang được trang bị trên người Hero (EquipSlot)
        foreach (var savedEquip in saveData.equippedItems)
        {
            EquipSlot targetEquipSlot = null;
            foreach (var eqSlot in equipSlots)
            {
                if (eqSlot != null && eqSlot.SlotType == savedEquip.slotType &&
                    eqSlot.GetComponentInChildren<DraggableItem>(true) == null)
                {
                    targetEquipSlot = eqSlot;
                    break;
                }
            }

            if (targetEquipSlot == null) continue;

            GameObject prefab = _itemPrefabDatabase.GetPrefabByName(savedEquip.itemPrefabName);
            if (prefab != null)
            {
                SpawnItemIntoSlot(prefab, targetEquipSlot.transform);
            }
        }
    }

    public static void ApplySavedEquippedBonuses(HeroManager hero)
    {
        ItemPrefabDatabase db = ItemPrefabDatabase.FindDefault();
        if (db != null)
            db.ApplySavedEquippedBonuses(hero);
    }

    public static void ApplySavedEquippedBonuses(TroopInfo stats)
    {
        ItemPrefabDatabase db = ItemPrefabDatabase.FindDefault();
        if (db != null)
            db.ApplySavedEquippedBonuses(stats);
    }

    public void SaveCurrentEquipmentLayout()
    {
        EnsureSlotsInitialized();
        if (_inventorySlots.Count == 0) return;

        EquipSlot[] equipSlots = GetComponentsInChildren<EquipSlot>(true);
        PlayerSaveManager.SaveEquipmentLayout(_inventorySlots.ToArray(), equipSlots);
    }

    private void SpawnItemIntoSlot(GameObject prefab, Transform slotTransform)
    {
        GameObject itemObj = Instantiate(prefab, slotTransform, false);
        itemObj.name = prefab.name;

        DraggableItem draggable = itemObj.GetComponent<DraggableItem>();
        if (draggable != null)
        {
            draggable.enabled = true;
            draggable.originalParent = slotTransform;
        }
    }

    private void RefreshEquipmentStats()
    {
        StartCoroutine(RefreshDelayed());
    }

    private IEnumerator RefreshDelayed()
    {
        yield return new WaitForEndOfFrame();
        SaveCurrentEquipmentLayout();
        UpdateHeroStatsFromEquipment();
    }

    private void UpdateHeroStatsFromEquipment()
    {
        HeroManager hero = FindObjectOfType<HeroManager>(true);
        if (hero != null)
        {
            hero.UpdateEquipmentStats();
        }

        if (_heroStatsUI != null)
        {
            _heroStatsUI.UpdateStats();
        }
    }
}
