using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEditor;
using UnityEngine.Networking;
using Unity.EditorCoroutines.Editor;
using System.Reflection;

// Khai báo cho Unity biết đây là giao diện tùy biến của lớp TroopDatabase
[CustomEditor(typeof(TroopDatabase))]
public class TroopDatabaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Vẽ giao diện mặc định của ScriptableObject (bao gồm ô nhập chuỗi link và list)
        DrawDefaultInspector();

        TroopDatabase db = (TroopDatabase)target;

        GUILayout.Space(15); // Tạo một khoảng cách nhỏ cho đẹp mắt

        // Tạo một nút bấm to, rõ ràng
        if (GUILayout.Button("Tải & Đồng Bộ Dữ Liệu Mới Nhất", GUILayout.Height(35)))
        {
            if (string.IsNullOrEmpty(db.sheetUrl))
            {
                EditorUtility.DisplayDialog("Lỗi", "Vui lòng điền link CSV của Google Sheet trước khi bấm đồng bộ!", "OK");
                return;
            }

            // Chạy Coroutine tải dữ liệu ngay trong Editor mà không cần Play game
            EditorCoroutineUtility.StartCoroutineOwnerless(DownloadSheetData(db));
        }
    }

    private IEnumerator DownloadSheetData(TroopDatabase db)
    {
        EditorUtility.DisplayProgressBar("Đang kết nối", "Đang tải dữ liệu lính từ Google Sheets...", 0.5f);

        using (UnityWebRequest webRequest = UnityWebRequest.Get(db.sheetUrl))
        {
            yield return webRequest.SendWebRequest();

            EditorUtility.ClearProgressBar();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError ||
                webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                EditorUtility.DisplayDialog("Thất bại", $"Lỗi kết nối: {webRequest.error}", "OK");
            }
            else
            {
                ParseCsv(webRequest.downloadHandler.text, db);
            }
        }
    }

    private void ParseCsv(string csvText, TroopDatabase db)
    {
        Undo.RecordObject(db, "Update Troop Database Automatically");
        db.troopList.Clear();

        string[] lines = csvText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length <= 1) return;

        // 1. Đọc hàng đầu tiên (Header) để lấy danh sách tên các cột
        string[] headers = lines[0].Split(',');
        for (int i = 0; i < headers.Length; i++)
        {
            headers[i] = headers[i].Trim(); // Xóa khoảng trắng thừa
        }

        // Lấy thông tin tất cả các biến (Fields) nằm trong class TroopInfo
        FieldInfo[] fields = typeof(TroopInfo).GetFields(BindingFlags.Public | BindingFlags.Instance);
        CultureInfo culture = CultureInfo.InvariantCulture;

        // 2. Duyệt qua từng hàng dữ liệu lính (từ dòng 1 trở đi)
        for (int i = 1; i < lines.Length; i++)
        {
            string[] columns = lines[i].Split(',');
            if (columns.Length < headers.Length) continue;

            // Tạo mới một Object trống
            TroopInfo newTroop = new TroopInfo();

            // 3. Tự động tìm và gán dữ liệu dựa theo tên cột trùng với tên biến
            for (int c = 0; c < headers.Length; c++)
            {
                string headerName = headers[c];
                string cellValue = columns[c].Trim();

                // Tìm biến trong class có tên giống hệt tên cột trên Google Sheet
                FieldInfo field = Array.Find(fields, f => f.Name.Equals(headerName, StringComparison.OrdinalIgnoreCase));

                if (field != null && !string.IsNullOrEmpty(cellValue))
                {
                    try
                    {
                        // Tự động ép kiểu dựa theo kiểu dữ liệu của biến trong C# Class
                        if (field.FieldType == typeof(int))
                        {
                            field.SetValue(newTroop, int.Parse(cellValue));
                        }
                        else if (field.FieldType == typeof(float))
                        {
                            field.SetValue(newTroop, float.Parse(cellValue, culture));
                        }
                        else if (field.FieldType == typeof(string))
                        {
                            field.SetValue(newTroop, cellValue);
                        }
                        else if (field.FieldType.IsEnum)
                        {
                            // Tự động chuyển text thành Enum (không phân biệt chữ hoa/thường)
                            object enumValue = Enum.Parse(field.FieldType, cellValue, true);
                            field.SetValue(newTroop, enumValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"Lỗi gán dữ liệu cột [{headerName}] tại dòng {i}: {ex.Message}");
                    }
                }
            }

            db.troopList.Add(newTroop);
        }

        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Thành công!", $"Đã tự động đồng bộ {db.troopList.Count} lính!", "OK");
    }
}