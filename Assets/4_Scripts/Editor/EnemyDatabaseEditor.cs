using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEditor;
using UnityEngine.Networking;
using Unity.EditorCoroutines.Editor;
using System.Reflection;

// Khai báo cho Unity biết đây là giao diện tùy biến của lớp EnemyDatabase
[CustomEditor(typeof(EnemyDatabase))]
public class EnemyDatabaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // Vẽ giao diện mặc định của ScriptableObject (bao gồm ô nhập chuỗi link và list)
        DrawDefaultInspector();

        EnemyDatabase db = (EnemyDatabase)target;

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

    private IEnumerator DownloadSheetData(EnemyDatabase db)
    {
        EditorUtility.DisplayProgressBar("Đang kết nối", "Đang tải dữ liệu quái vật từ Google Sheets...", 0.5f);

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

    private void ParseCsv(string csvText, EnemyDatabase db)
    {
        Undo.RecordObject(db, "Update Enemy Database Automatically");
        db.enemyList.Clear();

        string[] lines = csvText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length <= 1) return;

        // 1. Đọc hàng đầu tiên (Header) để lấy danh sách tên các cột
        string[] headers = lines[0].Split(',');
        for (int i = 0; i < headers.Length; i++)
        {
            headers[i] = headers[i].Trim(); // Xóa khoảng trắng thừa
        }

        // Lấy thông tin tất cả các biến (Fields) nằm trong class EnemyInfo
        FieldInfo[] fields = typeof(EnemyInfo).GetFields(BindingFlags.Public | BindingFlags.Instance);
        CultureInfo culture = CultureInfo.InvariantCulture;

        // 2. Duyệt qua từng hàng dữ liệu quái vật (từ dòng 1 trở đi)
        for (int i = 1; i < lines.Length; i++)
        {
            string[] columns = lines[i].Split(',');
            if (columns.Length < headers.Length) continue;

            // Tạo mới một Object trống
            EnemyInfo newEnemy = new EnemyInfo();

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
                            field.SetValue(newEnemy, int.Parse(cellValue));
                        }
                        else if (field.FieldType == typeof(float))
                        {
                            field.SetValue(newEnemy, float.Parse(cellValue, culture));
                        }
                        else if (field.FieldType == typeof(string))
                        {
                            field.SetValue(newEnemy, cellValue);
                        }
                        else if (field.FieldType.IsEnum)
                        {
                            // Tự động chuyển text thành Enum (không phân biệt chữ hoa/thường)
                            object enumValue = Enum.Parse(field.FieldType, cellValue, true);
                            field.SetValue(newEnemy, enumValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"Lỗi gán dữ liệu cột [{headerName}] tại dòng {i}: {ex.Message}");
                    }
                }
            }

            db.enemyList.Add(newEnemy);
        }

        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Thành công!", $"Đã tự động đồng bộ {db.enemyList.Count} quái vật!", "OK");
    }
}