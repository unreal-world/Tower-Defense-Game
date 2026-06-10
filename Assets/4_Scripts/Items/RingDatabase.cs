using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewRingDatabase", menuName = "Database/Ring Database")]
public class RingDatabase : ItemDatabase
{
    [Header("Ring Data List")]
    public List<RingInfo> ringList = new List<RingInfo>();

    public override ItemInfo GetItemInfo(int index)
    {
        if (index >= 0 && index < ringList.Count)
            return ringList[index];
        return null;
    }

    public override int GetItemCount() => ringList.Count;
}
