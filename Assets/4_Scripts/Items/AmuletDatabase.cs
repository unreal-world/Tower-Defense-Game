using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAmuletDatabase", menuName = "Database/Amulet Database")]
public class AmuletDatabase : ItemDatabase
{
    [Header("Amulet Data List")]
    public List<AmuletInfo> amuletList = new List<AmuletInfo>();

    public override ItemInfo GetItemInfo(int index)
    {
        if (index >= 0 && index < amuletList.Count)
            return amuletList[index];
        return null;
    }

    public override int GetItemCount() => amuletList.Count;
}
