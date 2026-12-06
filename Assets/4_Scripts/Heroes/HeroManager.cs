using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroManager : TroopManager
{
    public static event Action<HeroManager> OnHeroStatsChanged;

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

    private void Awake()
    {
        UpdateEquipmentStats();
    }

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
        float oldMaxHealth = Stats != null ? Stats.maxHealth : 0f;

        ResetEquipmentBonuses();

        // Tìm tất cả các EquipSlot trong Scene (bao gồm cả các slot bị ẩn)
        EquipSlot[] equipSlots = FindObjectsOfType<EquipSlot>(true);

        if (equipSlots != null && equipSlots.Length > 0)
        {
            foreach (var slot in equipSlots)
            {
                // Lấy item đang nằm trong slot trang bị này (kể cả khi panel đang ẩn)
                DraggableItem item = slot.GetComponentInChildren<DraggableItem>(true);
                if (item != null)
                {
                    AddEquipmentBonus(item);
                }
            }
        }
        else
        {
            // Nếu EquipmentPanel chưa được sinh ra trên Scene (vì chỉ load từ Prefab khi bấm nút),
            // nạp trực tiếp chỉ số từ các trang bị đã lưu trong PlayerSaveManager
            EquipmentPanel.ApplySavedEquippedBonuses(this);
        }

        // Đồng bộ lại máu hiện tại theo tỷ lệ khi MaxHealth thay đổi do mặc/tháo trang bị
        if (!IsDead && oldMaxHealth > 0f && _currentHealth > 0f && Stats != null && Stats.maxHealth > 0f)
        {
            float healthRatio = Mathf.Clamp01(_currentHealth / oldMaxHealth);
            SetHealthPercentage(healthRatio);
        }

        OnHeroStatsChanged?.Invoke(this);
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
        item.ItemInfo.ApplyBonus(this);
    }

    public void AddMinDamageBonus(float value) => _bonusMinDamage += value;
    public void AddMaxDamageBonus(float value) => _bonusMaxDamage += value;
    public void AddAttackSpeedBonus(float value) => _bonusAttackSpeed += value;
    public void AddPhysicalResistanceBonus(float value) => _bonusPhysicalResistance += value;
    public void AddMagicResistanceBonus(float value) => _bonusMagicResistance += value;
    public void AddMaxHealthBonus(float value) => _bonusMaxHealth += value;
    public void AddMoveSpeedBonus(float value) => _bonusMoveSpeed += value;
    public void AddCritRateBonus(float value) => _bonusCritRate += value;
    public void AddCritDamageBonus(float value) => _bonusCritDamage += value;

    protected override bool TryGetLockedEnemy(out EnemyManager enemy)
    {
        return base.TryGetLockedEnemy(out enemy);
    }

}
