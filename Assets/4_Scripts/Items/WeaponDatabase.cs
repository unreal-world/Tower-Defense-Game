using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponDatabase", menuName = "Database/Weapon Database")]
public class WeaponDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl;

    [Header("Weapon Data List")]
    public List<WeaponInfo> weaponList = new List<WeaponInfo>();
}
