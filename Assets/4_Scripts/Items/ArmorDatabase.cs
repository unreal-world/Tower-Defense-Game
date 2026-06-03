using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewArmorDatabase", menuName = "Database/Armor Database")]
public class ArmorDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl;

    [Header("Armor Data List")]
    public List<ArmorInfo> armorList = new List<ArmorInfo>();
}
