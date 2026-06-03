using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewShieldDatabase", menuName = "Database/Shield Database")]
public class ShieldDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl;

    [Header("Shield Data List")]
    public List<ShieldInfo> shieldList = new List<ShieldInfo>();
}
