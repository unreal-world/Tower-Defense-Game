using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewHelmetDatabase", menuName = "Database/Helmet Database")]
public class HelmetDatabase : ItemDatabase
{
    [Header("Helmet Data List")]
    public List<HelmetInfo> helmetList = new List<HelmetInfo>();

    public override ItemInfo GetItemInfo(int index)
    {
        if (index >= 0 && index < helmetList.Count)
            return helmetList[index];
        return null;
    }

    public override int GetItemCount() => helmetList.Count;
}
