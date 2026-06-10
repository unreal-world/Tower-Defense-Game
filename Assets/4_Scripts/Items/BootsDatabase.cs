using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewBootsDatabase", menuName = "Database/Boots Database")]
public class BootsDatabase : ItemDatabase
{
    [Header("Boots Data List")]
    public List<BootsInfo> bootsList = new List<BootsInfo>();

    public override ItemInfo GetItemInfo(int index)
    {
        if (index >= 0 && index < bootsList.Count)
            return bootsList[index];
        return null;
    }

    public override int GetItemCount() => bootsList.Count;
}
