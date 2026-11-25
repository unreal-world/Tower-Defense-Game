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

    private bool _hasLoadedFromSave = false;

    private void Awake()
    {
        if (_heroStatsUI == null)
        {
            _heroStatsUI = GetComponentInChildren<HeroStatsUI>(true);
        }

        if (_itemZone == null)
        {
            Transform zone = transform.Find("ItemZone");
            _itemZone = zone != null ? zone : transform;
        }

#if UNITY_EDITOR
        if (_itemPrefabs == null || _itemPrefabs.Count == 0)
        {
            _itemPrefabs = new List<GameObject>();
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/1_Prefabs/Items" });
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab != null)
                    _itemPrefabs.Add(prefab);
            }
        }
#endif

        EnsureItemsLoadedFromSave();
    }

    private void Start()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }

        EnsureItemsLoadedFromSave();
    }

    private void OnEnable()
    {
        DraggableItem.OnItemDragEnd += RefreshEquipmentStats;
        EnsureItemsLoadedFromSave();
        UpdateHeroStatsFromEquipment();
    }

    private void OnDisable()
    {
        DraggableItem.OnItemDragEnd -= RefreshEquipmentStats;
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        EnsureItemsLoadedFromSave();
        UpdateHeroStatsFromEquipment();
    }

    public void EnsureItemsLoadedFromSave()
    {
        if (_hasLoadedFromSave) return;

        if (_itemZone == null)
        {
            Transform zone = transform.Find("ItemZone");
            _itemZone = zone != null ? zone : transform;
        }

#if UNITY_EDITOR
        if (_itemPrefabs == null || _itemPrefabs.Count == 0)
        {
            _itemPrefabs = new List<GameObject>();
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/1_Prefabs/Items" });
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab != null)
                    _itemPrefabs.Add(prefab);
            }
        }
#endif

        if (_itemPrefabs == null || _itemPrefabs.Count == 0)
            return;

        _hasLoadedFromSave = true;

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

    public void SaveCurrentEquipmentLayout()
    {
        if (_itemZone == null)
        {
            Transform zone = transform.Find("ItemZone");
            _itemZone = zone != null ? zone : transform;
        }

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

    private GameObject FindItemPrefabByName(string prefabName)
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
