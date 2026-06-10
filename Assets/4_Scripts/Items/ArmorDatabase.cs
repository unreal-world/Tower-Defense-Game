using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewArmorDatabase", menuName = "Database/Armor Database")]
public class ArmorDatabase : ItemDatabase
{
    [Header("Armor Data List")]
    public List<ArmorInfo> armorList = new List<ArmorInfo>();

    public override ItemInfo GetItemInfo(int index)
    {
        if (index >= 0 && index < armorList.Count)
            return armorList[index];
        return null;
    }

    public override int GetItemCount() => armorList.Count;
}
