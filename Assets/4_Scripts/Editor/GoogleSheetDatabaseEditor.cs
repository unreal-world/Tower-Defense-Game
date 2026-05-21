using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEditor;
using UnityEngine.Networking;
using Unity.EditorCoroutines.Editor;
using System.Reflection;

public abstract class GoogleSheetDatabaseEditor<TDatabase, TItem> : Editor 
    where TDatabase : ScriptableObject 
    where TItem : new()
{
    public override void OnInspectorGUI()
    {
        // Vẽ giao diện mặc định của ScriptableObject
        DrawDefaultInspector();

        TDatabase db = (TDatabase)target;

        GUILayout.Space(15); // Tạo một khoảng cách nhỏ cho đẹp mắt

        // Tạo một nút bấm to, rõ ràng
        if (GUILayout.Button("Tải & Đồng Bộ Dữ Liệu Mới Nhất", GUILayout.Height(35)))
        {
            if (string.IsNullOrEmpty(GetSheetUrl(db)))
            {
                EditorUtility.DisplayDialog("Lỗi", "Vui lòng điền link CSV của Google Sheet trước khi bấm đồng bộ!", "OK");
                return;
            }

            // Chạy Coroutine tải dữ liệu ngay trong Editor mà không cần Play game
            EditorCoroutineUtility.StartCoroutineOwnerless(DownloadSheetData(db));
        }

        GUILayout.Space(5);

        // Đổi màu nút thành đỏ để cảnh báo hành động xóa
        GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
        if (GUILayout.Button("Xóa Toàn Bộ Dữ Liệu", GUILayout.Height(30)))
        {
            if (EditorUtility.DisplayDialog("Cảnh báo!", $"Bạn có chắc chắn muốn XÓA SẠCH toàn bộ dữ liệu {GetDataTypeName()} hiện tại không?\nHành động này không thể hoàn tác.", "Xóa ngay", "Hủy bỏ"))
            {
                Undo.RecordObject(db, $"Clear {typeof(TDatabase).Name}");
                ClearList(db);
                EditorUtility.SetDirty(db);
                AssetDatabase.SaveAssets();
                Debug.Log($"Đã xóa toàn bộ dữ liệu trong {typeof(TDatabase).Name}.");
            }
        }
        GUI.backgroundColor = Color.white; // Trả lại màu mặc định
    }

    private IEnumerator DownloadSheetData(TDatabase db)
    {
        EditorUtility.DisplayProgressBar("Đang kết nối", $"Đang tải dữ liệu {GetDataTypeName()} từ Google Sheets...", 0.5f);

        using (UnityWebRequest webRequest = UnityWebRequest.Get(GetSheetUrl(db)))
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

    private void ParseCsv(string csvText, TDatabase db)
    {
        Undo.RecordObject(db, $"Update {typeof(TDatabase).Name} Automatically");
        ClearList(db);

        string[] lines = csvText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length <= 1) return;

        // 1. Đọc hàng đầu tiên (Header) để lấy danh sách tên các cột
        string[] headers = lines[0].Split(',');
        for (int i = 0; i < headers.Length; i++)
        {
            headers[i] = headers[i].Trim(); // Xóa khoảng trắng thừa
        }

        // Lấy thông tin tất cả các biến (Fields) nằm trong class TItem
        FieldInfo[] fields = typeof(TItem).GetFields(BindingFlags.Public | BindingFlags.Instance);
        CultureInfo culture = CultureInfo.InvariantCulture;

        // 2. Duyệt qua từng hàng dữ liệu (từ dòng 1 trở đi)
        for (int i = 1; i < lines.Length; i++)
        {
            string[] columns = lines[i].Split(',');
            if (columns.Length < headers.Length) continue;

            // Tạo mới một Object trống
            TItem newItem = new TItem();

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
                            field.SetValue(newItem, int.Parse(cellValue));
                        }
                        else if (field.FieldType == typeof(float))
                        {
                            field.SetValue(newItem, float.Parse(cellValue, culture));
                        }
                        else if (field.FieldType == typeof(string))
                        {
                            field.SetValue(newItem, cellValue);
                        }
                        else if (field.FieldType.IsEnum)
                        {
                            // Tự động chuyển text thành Enum (không phân biệt chữ hoa/thường)
                            object enumValue = Enum.Parse(field.FieldType, cellValue, true);
                            field.SetValue(newItem, enumValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"Lỗi gán dữ liệu cột [{headerName}] tại dòng {i}: {ex.Message}");
                    }
                }
            }

            AddItem(db, newItem);
        }

        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Thành công!", $"Đã tự động đồng bộ {GetListCount(db)} {GetDataTypeName()}!", "OK");
    }

    // Các hàm abstract yêu cầu class con phải cung cấp
    protected abstract string GetSheetUrl(TDatabase db);
    protected abstract void ClearList(TDatabase db);
    protected abstract void AddItem(TDatabase db, TItem item);
    protected abstract int GetListCount(TDatabase db);
    protected abstract string GetDataTypeName();
}
