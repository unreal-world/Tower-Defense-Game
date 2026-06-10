using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewShieldDatabase", menuName = "Database/Shield Database")]
public class ShieldDatabase : ItemDatabase
{
    [Header("Shield Data List")]
    public List<ShieldInfo> shieldList = new List<ShieldInfo>();

    public override ItemInfo GetItemInfo(int index)
    {
        if (index >= 0 && index < shieldList.Count)
            return shieldList[index];
        return null;
    }

    public override int GetItemCount() => shieldList.Count;
}
