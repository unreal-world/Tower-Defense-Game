using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAmuletDatabase", menuName = "Database/Amulet Database")]
public class AmuletDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl;

    [Header("Amulet Data List")]
    public List<AmuletInfo> amuletList = new List<AmuletInfo>();
}
