using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewHelmetDatabase", menuName = "Database/Helmet Database")]
public class HelmetDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl;

    [Header("Helmet Data List")]
    public List<HelmetInfo> helmetList = new List<HelmetInfo>();
}
