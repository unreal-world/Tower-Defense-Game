using System;
using System.IO;
using UnityEngine;

namespace TowerDefense.Map
{
    public static class MapSaveManager
    {
        private const string SAVE_KEY = "TowerDefense_MapData_Save";
        private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "tower_defense_map_save.json");

        public static void SaveMap(MapGraphData mapData)
        {
            if (mapData == null) return;

            try
            {
                string json = JsonUtility.ToJson(mapData, true);
                File.WriteAllText(SaveFilePath, json);
                PlayerPrefs.SetString(SAVE_KEY, json);
                PlayerPrefs.Save();
                Debug.Log($"[MapSaveManager] Saved map successfully to {SaveFilePath}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[MapSaveManager] Error saving map: {ex.Message}");
            }
        }

        public static MapGraphData LoadMap()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    string json = File.ReadAllText(SaveFilePath);
                    MapGraphData data = JsonUtility.FromJson<MapGraphData>(json);
                    if (data != null && data.nodes.Count > 0)
                    {
                        Debug.Log($"[MapSaveManager] Map loaded successfully from file ({data.nodes.Count} nodes).");
                        return data;
                    }
                }

                if (PlayerPrefs.HasKey(SAVE_KEY))
                {
                    string json = PlayerPrefs.GetString(SAVE_KEY);
                    MapGraphData data = JsonUtility.FromJson<MapGraphData>(json);
                    if (data != null && data.nodes.Count > 0)
                    {
                        Debug.Log("[MapSaveManager] Map loaded successfully from PlayerPrefs.");
                        return data;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[MapSaveManager] Error loading map save: {ex.Message}");
            }

            return null;
        }

        public static bool HasSavedMap()
        {
            if (File.Exists(SaveFilePath)) return true;
            return PlayerPrefs.HasKey(SAVE_KEY);
        }

        public static void ClearSavedMap()
        {
            try
            {
                if (File.Exists(SaveFilePath))
                {
                    File.Delete(SaveFilePath);
                }
                PlayerPrefs.DeleteKey(SAVE_KEY);
                PlayerPrefs.Save();
                Debug.Log("[MapSaveManager] Save data cleared.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[MapSaveManager] Error clearing map save: {ex.Message}");
            }
        }
    }
}
