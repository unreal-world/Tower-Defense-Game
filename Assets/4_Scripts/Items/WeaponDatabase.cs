using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponDatabase", menuName = "Database/Weapon Database")]
public class WeaponDatabase : ItemDatabase
{
    [Header("Weapon Data List")]
    public List<WeaponInfo> weaponList = new List<WeaponInfo>();

    public override ItemInfo GetItemInfo(int index)
    {
        if (index >= 0 && index < weaponList.Count)
            return weaponList[index];
        return null;
    }

    public override int GetItemCount() => weaponList.Count;
}
