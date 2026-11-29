using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentPanel : BaseUIPanel
{
    [SerializeField] private Button _closeBtn;
    [SerializeField] private HeroStatsUI _heroStatsUI;
    [SerializeField] private Transform _itemZone;

    [Header("All Item Prefabs (For Loading Saved Items)")]
    [SerializeField] private List<GameObject> _itemPrefabs = new List<GameObject>();

    private void Awake()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }
    }

    private void OnEnable()
    {
        DraggableItem.OnItemDragEnd += RefreshEquipmentStats;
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
        SyncItemsFromSave();
        UpdateHeroStatsFromEquipment();
    }

    public void SyncItemsFromSave()
    {
        if (_itemZone == null || _itemPrefabs == null || _itemPrefabs.Count == 0)
            return;

        InventorySlot[] inventorySlots = _itemZone.GetComponentsInChildren<InventorySlot>(true);
        EquipSlot[] equipSlots = GetComponentsInChildren<EquipSlot>(true);

        PlayerSaveData saveData = PlayerSaveManager.Data;

        // 1. Khôi phục các item nằm trong túi đồ (InventorySlot)
        foreach (var savedInv in saveData.inventoryItems)
        {
            if (savedInv.slotIndex < 0 || savedInv.slotIndex >= inventorySlots.Length)
                continue;

            InventorySlot targetSlot = inventorySlots[savedInv.slotIndex];
            if (targetSlot == null || targetSlot.GetComponentInChildren<DraggableItem>(true) != null)
                continue;

            GameObject prefab = FindItemPrefabByName(savedInv.itemPrefabName);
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

            GameObject prefab = FindItemPrefabByName(savedEquip.itemPrefabName);
            if (prefab != null)
            {
                SpawnItemIntoSlot(prefab, targetEquipSlot.transform);
            }
        }
    }

    public static void ApplySavedEquippedBonuses(HeroManager hero)
    {
        if (hero == null) return;

        PlayerSaveData saveData = PlayerSaveManager.Data;
        if (saveData == null || saveData.equippedItems == null) return;

        foreach (var savedEquip in saveData.equippedItems)
        {
            ItemInfo info = ResolveItemInfoByPrefabName(savedEquip.itemPrefabName);
            if (info != null)
            {
                info.ApplyBonus(hero);
            }
        }
    }

    public static void ApplySavedEquippedBonuses(TroopInfo stats)
    {
        if (stats == null) return;

        PlayerSaveData saveData = PlayerSaveManager.Data;
        if (saveData == null || saveData.equippedItems == null) return;

        foreach (var savedEquip in saveData.equippedItems)
        {
            ItemInfo info = ResolveItemInfoByPrefabName(savedEquip.itemPrefabName);
            if (info != null)
            {
                info.ApplyBonus(stats);
            }
        }
    }

    private static ItemInfo ResolveItemInfoByPrefabName(string prefabName)
    {
        if (string.IsNullOrEmpty(prefabName)) return null;

        EquipmentPanel panelSource = FindObjectOfType<EquipmentPanel>(true);
        if (panelSource == null && UIManager.Instance != null && UIManager.Instance.EquipmentPanelPrefab != null)
        {
            panelSource = UIManager.Instance.EquipmentPanelPrefab.GetComponent<EquipmentPanel>();
        }
#if UNITY_EDITOR
        if (panelSource == null)
        {
            GameObject equipPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/EquipmentPanel.prefab");
            if (equipPrefab != null)
                panelSource = equipPrefab.GetComponent<EquipmentPanel>();
        }
#endif

        if (panelSource != null)
        {
            GameObject itemPrefab = panelSource.FindItemPrefabByName(prefabName);
            if (itemPrefab != null)
            {
                DraggableItem draggable = itemPrefab.GetComponent<DraggableItem>();
                if (draggable != null)
                    return draggable.ItemInfo;
            }
        }

        return null;
    }

    public void SaveCurrentEquipmentLayout()
    {
        if (_itemZone == null) return;

        InventorySlot[] inventorySlots = _itemZone.GetComponentsInChildren<InventorySlot>(true);
        EquipSlot[] equipSlots = GetComponentsInChildren<EquipSlot>(true);
        PlayerSaveManager.SaveEquipmentLayout(inventorySlots, equipSlots);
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

    public GameObject FindItemPrefabByName(string prefabName)
    {
        if (string.IsNullOrEmpty(prefabName) || _itemPrefabs == null)
            return null;

        foreach (var prefab in _itemPrefabs)
        {
            if (prefab != null && prefab.name == prefabName)
                return prefab;
        }
        return null;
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
