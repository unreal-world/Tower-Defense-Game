using System;
using UnityEngine;

public enum ItemType
{
    Weapon,
    Helmet,
    Armor,
    Shield,
    Boots,
    Ring,
    Amulet
}

[Serializable]
public class ItemInfo
{
    public string id;
    public string itemName;
    public ItemType itemType;
    [TextArea] public string description;
}

[Serializable]
public class WeaponInfo : ItemInfo
{
    public float minDamage;
    public float maxDamage;
    public float attackSpeed;
}

[Serializable]
public class ShieldInfo : ItemInfo
{
    public float physicalResistance;
}

[Serializable]
public class RingInfo : ItemInfo
{
    public float critRate;
}

[Serializable]
public class HelmetInfo : ItemInfo
{
    public float maxHealth;
}

[Serializable]
public class ArmorInfo : ItemInfo
{
    public float magicResistance;
}

[Serializable]
public class BootsInfo : ItemInfo
{
    public float moveSpeed;
}

[Serializable]
public class AmuletInfo : ItemInfo
{
    public float critDamage;
}

