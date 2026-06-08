using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroManager : TroopManager
{
    [Header("Hero Settings")]
    [SerializeField] private HeroDatabase _heroDatabase;
    [SerializeField] private int _heroIndex = 0;

    // Các biến lưu trữ chỉ số cộng thêm từ trang bị
    private float _bonusMinDamage;
    private float _bonusMaxDamage;
    private float _bonusAttackSpeed;
    private float _bonusPhysicalResistance;
    private float _bonusMagicResistance;
    private float _bonusMaxHealth;
    private float _bonusMoveSpeed;
    private float _bonusCritRate;
    private float _bonusCritDamage;

    protected override TroopInfo Stats
    {
        get
        {
            if (_heroDatabase == null || _heroIndex < 0 || _heroIndex >= _heroDatabase.heroList.Count)
                return null;

            var hero = _heroDatabase.heroList[_heroIndex];
            return new TroopInfo
            {
                troopName = hero.heroName,
                minDamage = hero.minDamage + _bonusMinDamage,
                maxDamage = hero.maxDamage + _bonusMaxDamage,
                attackSpeed = hero.attackSpeed + _bonusAttackSpeed,
                physicalResistance = hero.physicalResistance + _bonusPhysicalResistance,
                magicResistance = hero.magicResistance + _bonusMagicResistance,
                maxHealth = hero.maxHealth + _bonusMaxHealth,
                critRate = hero.critRate + _bonusCritRate,
                critDamage = hero.critDamage + _bonusCritDamage,
                moveSpeed = hero.moveSpeed + _bonusMoveSpeed,
                damageType = hero.damageType
            };
        }
    }

    public void UpdateEquipmentStats()
    {
        ResetEquipmentBonuses();

        // Tìm tất cả các EquipSlot trong Scene (bao gồm cả các slot bị ẩn)
        EquipSlot[] equipSlots = FindObjectsOfType<EquipSlot>(true);
        Debug.Log($"[HeroManager] Tìm thấy {equipSlots.Length} EquipSlot trong Scene.");

        foreach (var slot in equipSlots)
        {
            // Lấy item đang nằm trong slot trang bị này
            DraggableItem item = slot.GetComponentInChildren<DraggableItem>();
            if (item != null)
            {
                Debug.Log($"[HeroManager] Phát hiện item '{item.gameObject.name}' (Loại: {item.ItemType}) nằm trong slot '{slot.gameObject.name}'");
                if (item.ItemInfo != null)
                {
                    Debug.Log($"[HeroManager] Dữ liệu ItemInfo tải thành công: Tên = {item.ItemInfo.itemName}");
                }
                else
                {
                    Debug.LogWarning($"[HeroManager] LỖI: ItemInfo của '{item.gameObject.name}' bị NULL! Kiểm tra xem đã gán Database và Index trên Prefab chưa.");
                }
                AddEquipmentBonus(item);
            }
        }

        Debug.Log($"[HeroManager] Đã cập nhật xong bonus chỉ số trang bị: Máu +{_bonusMaxHealth}, Sát thương +[{_bonusMinDamage} - {_bonusMaxDamage}]");
    }

    private void ResetEquipmentBonuses()
    {
        _bonusMinDamage = 0;
        _bonusMaxDamage = 0;
        _bonusAttackSpeed = 0;
        _bonusPhysicalResistance = 0;
        _bonusMagicResistance = 0;
        _bonusMaxHealth = 0;
        _bonusMoveSpeed = 0;
        _bonusCritRate = 0;
        _bonusCritDamage = 0;
    }

    private void AddEquipmentBonus(DraggableItem item)
    {
        if (item == null || item.ItemInfo == null) return;

        ItemInfo info = item.ItemInfo;

        if (info is WeaponInfo weapon)
        {
            _bonusMinDamage += weapon.minDamage;
            _bonusMaxDamage += weapon.maxDamage;
            _bonusAttackSpeed += weapon.attackSpeed;
        }
        else if (info is HelmetInfo helmet)
        {
            _bonusMaxHealth += helmet.maxHealth;
        }
        else if (info is ArmorInfo armor)
        {
            _bonusMagicResistance += armor.magicResistance;
        }
        else if (info is ShieldInfo shield)
        {
            _bonusPhysicalResistance += shield.physicalResistance;
        }
        else if (info is BootsInfo boots)
        {
            _bonusMoveSpeed += boots.moveSpeed;
        }
        else if (info is RingInfo ring)
        {
            _bonusCritRate += ring.critRate;
        }
        else if (info is AmuletInfo amulet)
        {
            _bonusCritDamage += amulet.critDamage;
        }
    }
}
