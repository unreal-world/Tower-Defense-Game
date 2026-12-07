using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class SavedInventorySlotData
{
    public int slotIndex;
    public string itemPrefabName;
}

[Serializable]
public class SavedEquipSlotData
{
    public ItemType slotType;
    public string itemPrefabName;
}

[Serializable]
public class PlayerSaveData
{
    public bool isInitialized = false;
    public int money = 1000;
    public List<string> purchasedItemNames = new List<string>();
    public List<SavedInventorySlotData> inventoryItems = new List<SavedInventorySlotData>();
    public List<SavedEquipSlotData> equippedItems = new List<SavedEquipSlotData>();
    public List<string> completedMapNames = new List<string>();
}

public static class PlayerSaveManager
{
    private const string SAVE_KEY = "TowerDefense_PlayerInventory_Save";
    private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "tower_defense_player_save.json");

    private static PlayerSaveData _cachedData;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCacheOnPlay()
    {
        _cachedData = null;
    }

    public static PlayerSaveData Data
    {
        get
        {
            if (_cachedData == null)
                Load();
            return _cachedData;
        }
    }

    public static PlayerSaveData Load(int defaultMoney = 1000)
    {
        if (_cachedData != null && _cachedData.isInitialized)
            return _cachedData;

        try
        {
            if (File.Exists(SaveFilePath))
            {
                string json = File.ReadAllText(SaveFilePath);
                PlayerSaveData loaded = JsonUtility.FromJson<PlayerSaveData>(json);
                if (loaded != null && loaded.isInitialized)
                {
                    _cachedData = loaded;
                    return _cachedData;
                }
            }

            if (PlayerPrefs.HasKey(SAVE_KEY))
            {
                string json = PlayerPrefs.GetString(SAVE_KEY);
                PlayerSaveData loaded = JsonUtility.FromJson<PlayerSaveData>(json);
                if (loaded != null && loaded.isInitialized)
                {
                    _cachedData = loaded;
                    return _cachedData;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[PlayerSaveManager] Error loading player save: {ex.Message}");
        }

        _cachedData = new PlayerSaveData
        {
            isInitialized = true,
            money = defaultMoney
        };
        Save();
        return _cachedData;
    }

    public static void Save()
    {
        if (_cachedData == null) return;

        try
        {
            string json = JsonUtility.ToJson(_cachedData, true);
            File.WriteAllText(SaveFilePath, json);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();
        }
        catch (Exception ex)
        {
            Debug.LogError($"[PlayerSaveManager] Error saving player data: {ex.Message}");
        }
    }

    public static int GetMoney(int defaultMoney = 1000)
    {
        if (_cachedData == null)
            Load(defaultMoney);
        return _cachedData.money;
    }

    public static void SetMoney(int amount)
    {
        Data.money = Mathf.Max(0, amount);
        Save();
    }

    public static void AddMoney(int amount)
    {
        if (amount <= 0) return;
        Data.money += amount;
        Save();
    }

    public static bool IsItemPurchased(string prefabName)
    {
        if (string.IsNullOrEmpty(prefabName)) return false;
        return Data.purchasedItemNames.Contains(prefabName);
    }

    public static bool IsMapCompleted(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return false;
        PlayerSaveData data = Data;
        if (data.completedMapNames == null)
            data.completedMapNames = new List<string>();
        return data.completedMapNames.Contains(sceneName);
    }

    public static void MarkMapCompleted(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        PlayerSaveData data = Data;
        if (data.completedMapNames == null)
            data.completedMapNames = new List<string>();

        if (!data.completedMapNames.Contains(sceneName))
        {
            data.completedMapNames.Add(sceneName);
            Save();
        }
    }

    public static void RecordPurchase(string prefabName, int price, int inventorySlotIndex)
    {
        PlayerSaveData data = Data;
        data.money = Mathf.Max(0, data.money - price);

        if (!data.purchasedItemNames.Contains(prefabName))
        {
            data.purchasedItemNames.Add(prefabName);
        }

        if (inventorySlotIndex >= 0)
        {
            data.inventoryItems.RemoveAll(x => x.slotIndex == inventorySlotIndex);
            data.inventoryItems.Add(new SavedInventorySlotData
            {
                slotIndex = inventorySlotIndex,
                itemPrefabName = prefabName
            });
        }

        Save();
    }

    public static void SaveEquipmentLayout(InventorySlot[] inventorySlots, EquipSlot[] equipSlots)
    {
        PlayerSaveData data = Data;
        data.inventoryItems.Clear();
        data.equippedItems.Clear();

        if (inventorySlots != null)
        {
            for (int i = 0; i < inventorySlots.Length; i++)
            {
                if (inventorySlots[i] == null) continue;
                DraggableItem item = inventorySlots[i].GetComponentInChildren<DraggableItem>(true);
                if (item != null)
                {
                    data.inventoryItems.Add(new SavedInventorySlotData
                    {
                        slotIndex = i,
                        itemPrefabName = CleanPrefabName(item.gameObject.name)
                    });
                }
            }
        }

        if (equipSlots != null)
        {
            foreach (var slot in equipSlots)
            {
                if (slot == null) continue;
                DraggableItem item = slot.GetComponentInChildren<DraggableItem>(true);
                if (item != null)
                {
                    data.equippedItems.Add(new SavedEquipSlotData
                    {
                        slotType = slot.SlotType,
                        itemPrefabName = CleanPrefabName(item.gameObject.name)
                    });
                }
            }
        }

        Save();
    }

    public static void ClearSave(int defaultMoney = 1000)
    {
        try
        {
            if (File.Exists(SaveFilePath))
                File.Delete(SaveFilePath);

            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerPrefs.Save();
        }
        catch (Exception ex)
        {
            Debug.LogError($"[PlayerSaveManager] Error clearing save: {ex.Message}");
        }

        _cachedData = new PlayerSaveData
        {
            isInitialized = true,
            money = defaultMoney
        };
    }

    private static string CleanPrefabName(string name)
    {
        if (string.IsNullOrEmpty(name)) return string.Empty;
        return name.Replace("(Clone)", "").Trim();
    }

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Reset Player Shop & Inventory Save")]
    private static void ResetSaveMenuItem()
    {
        ClearSave(1000);
        Debug.Log("[PlayerSaveManager] Đã reset tiền về 1000$ và xóa dữ liệu trang bị đã mua!");
    }
#endif
}
