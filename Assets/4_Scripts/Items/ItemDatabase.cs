using UnityEngine;

public abstract class ItemDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl;

    public abstract ItemInfo GetItemInfo(int index);
    public abstract int GetItemCount();
}
