using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewBootsDatabase", menuName = "Database/Boots Database")]
public class BootsDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl;

    [Header("Boots Data List")]
    public List<BootsInfo> bootsList = new List<BootsInfo>();
}
