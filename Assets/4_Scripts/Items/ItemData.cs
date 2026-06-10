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

    public virtual void ApplyBonus(HeroManager hero)
    {
    }
}

[Serializable]
public class WeaponInfo : ItemInfo
{
    public float minDamage;
    public float maxDamage;
    public float attackSpeed;

    public override void ApplyBonus(HeroManager hero)
    {
        hero.AddMinDamageBonus(minDamage);
        hero.AddMaxDamageBonus(maxDamage);
        hero.AddAttackSpeedBonus(attackSpeed);
    }
}

[Serializable]
public class ShieldInfo : ItemInfo
{
    public float physicalResistance;

    public override void ApplyBonus(HeroManager hero)
    {
        hero.AddPhysicalResistanceBonus(physicalResistance);
    }
}

[Serializable]
public class RingInfo : ItemInfo
{
    public float critRate;

    public override void ApplyBonus(HeroManager hero)
    {
        hero.AddCritRateBonus(critRate);
    }
}

[Serializable]
public class HelmetInfo : ItemInfo
{
    public float maxHealth;

    public override void ApplyBonus(HeroManager hero)
    {
        hero.AddMaxHealthBonus(maxHealth);
    }
}

[Serializable]
public class ArmorInfo : ItemInfo
{
    public float magicResistance;

    public override void ApplyBonus(HeroManager hero)
    {
        hero.AddMagicResistanceBonus(magicResistance);
    }
}

[Serializable]
public class BootsInfo : ItemInfo
{
    public float moveSpeed;

    public override void ApplyBonus(HeroManager hero)
    {
        hero.AddMoveSpeedBonus(moveSpeed);
    }
}

[Serializable]
public class AmuletInfo : ItemInfo
{
    public float critDamage;

    public override void ApplyBonus(HeroManager hero)
    {
        hero.AddCritDamageBonus(critDamage);
    }
}

