using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemPrefabDatabase", menuName = "Database/Item Prefab Database")]
public class ItemPrefabDatabase : ScriptableObject
{
    public const string DefaultAssetPath = "Assets/7_ScriptableObjects/ItemPrefabDatabase.asset";

    [Header("All Item Prefabs (Shared by Shop & Equipment)")]
    public List<GameObject> itemPrefabs = new List<GameObject>();

    public int Count => itemPrefabs != null ? itemPrefabs.Count : 0;

    public GameObject GetPrefabByName(string prefabName)
    {
        if (string.IsNullOrEmpty(prefabName) || itemPrefabs == null)
            return null;

        for (int i = 0; i < itemPrefabs.Count; i++)
        {
            GameObject prefab = itemPrefabs[i];
            if (prefab != null && prefab.name == prefabName)
                return prefab;
        }

        return null;
    }

    public ItemInfo GetItemInfoByPrefabName(string prefabName)
    {
        GameObject prefab = GetPrefabByName(prefabName);
        if (prefab == null) return null;

        DraggableItem draggable = prefab.GetComponent<DraggableItem>();
        return draggable != null ? draggable.ItemInfo : null;
    }

    public void ApplySavedEquippedBonuses(HeroManager hero)
    {
        if (hero == null) return;

        PlayerSaveData saveData = PlayerSaveManager.Data;
        if (saveData == null || saveData.equippedItems == null) return;

        foreach (var savedEquip in saveData.equippedItems)
        {
            ItemInfo info = GetItemInfoByPrefabName(savedEquip.itemPrefabName);
            if (info != null)
            {
                info.ApplyBonus(hero);
            }
        }
    }

    public void ApplySavedEquippedBonuses(TroopInfo stats)
    {
        if (stats == null) return;

        PlayerSaveData saveData = PlayerSaveManager.Data;
        if (saveData == null || saveData.equippedItems == null) return;

        foreach (var savedEquip in saveData.equippedItems)
        {
            ItemInfo info = GetItemInfoByPrefabName(savedEquip.itemPrefabName);
            if (info != null)
            {
                info.ApplyBonus(stats);
            }
        }
    }

    public static ItemPrefabDatabase FindDefault()
    {
        EquipmentPanel equipPanel = FindObjectOfType<EquipmentPanel>(true);
        if (equipPanel != null && equipPanel.ItemPrefabDatabase != null)
            return equipPanel.ItemPrefabDatabase;

        if (UIManager.Instance != null && UIManager.Instance.EquipmentPanelPrefab != null)
        {
            EquipmentPanel prefabPanel = UIManager.Instance.EquipmentPanelPrefab.GetComponent<EquipmentPanel>();
            if (prefabPanel != null && prefabPanel.ItemPrefabDatabase != null)
                return prefabPanel.ItemPrefabDatabase;
        }

        ItemPrefabDatabase[] loaded = Resources.FindObjectsOfTypeAll<ItemPrefabDatabase>();
        if (loaded != null && loaded.Length > 0)
            return loaded[0];

#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<ItemPrefabDatabase>(DefaultAssetPath);
#else
        return null;
#endif
    }
}
