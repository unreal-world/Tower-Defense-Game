using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewRingDatabase", menuName = "Database/Ring Database")]
public class RingDatabase : ScriptableObject
{
    [Header("Cấu hình kết nối Google Sheet")]
    [Tooltip("Dán link CSV xuất bản từ Google Sheets của bạn vào đây")]
    public string sheetUrl;

    [Header("Ring Data List")]
    public List<RingInfo> ringList = new List<RingInfo>();
}
