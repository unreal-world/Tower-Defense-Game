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
    public int price;
    [TextArea] public string description;

    public virtual void ApplyBonus(HeroManager hero)
    {
    }

    public virtual void ApplyBonus(TroopInfo stats)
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

    public override void ApplyBonus(TroopInfo stats)
    {
        stats.minDamage += minDamage;
        stats.maxDamage += maxDamage;
        stats.attackSpeed += attackSpeed;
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

    public override void ApplyBonus(TroopInfo stats)
    {
        stats.physicalResistance += physicalResistance;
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

    public override void ApplyBonus(TroopInfo stats)
    {
        stats.critRate += critRate;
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

    public override void ApplyBonus(TroopInfo stats)
    {
        stats.maxHealth += maxHealth;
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

    public override void ApplyBonus(TroopInfo stats)
    {
        stats.magicResistance += magicResistance;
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

    public override void ApplyBonus(TroopInfo stats)
    {
        stats.moveSpeed += moveSpeed;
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

    public override void ApplyBonus(TroopInfo stats)
    {
        stats.critDamage += critDamage;
    }
}

