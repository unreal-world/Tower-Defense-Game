using UnityEngine;

public interface IStatsProvider
{
    string GetName();
    string GetUnitType();
    Sprite GetAvatar();
    bool HasHP();
    float GetCurrentHP();
    float GetMaxHP();
    float GetMinDamage();
    float GetMaxDamage();
    float GetAttackSpeed();
    float GetAttackRange();
    DamageType GetDamageType();
    float GetPhysicalResistance();
    float GetMagicResistance();
    float GetCritRate();
    float GetCritDamage();
    bool IsActive(); // Returns true if the object is alive/valid
}
