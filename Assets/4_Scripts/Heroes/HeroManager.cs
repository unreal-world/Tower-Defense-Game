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

        foreach (var slot in equipSlots)
        {
            // Lấy item đang nằm trong slot trang bị này
            DraggableItem item = slot.GetComponentInChildren<DraggableItem>();
            if (item != null)
            {
                AddEquipmentBonus(item);
            }
        }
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
        // 1. Ưu tiên kẻ địch khóa trực tiếp Hero (nếu có)
        if (base.TryGetLockedEnemy(out enemy))
        {
            return true;
        }

        // 2. Nếu Hero không bị kẻ địch nào khóa trực tiếp:
        // Tìm kẻ địch gần nhất đang đánh Troop khác và Hero đang nằm trong tầm phát hiện (DetectionRange) của kẻ địch đó
        EnemyManager assistEnemy = FindEnemyTargetingTroopInRange();
        if (assistEnemy != null)
        {
            _enemyTarget = assistEnemy.transform;
            _currentEnemyManager = assistEnemy;
            _currentEnemyMovement = assistEnemy.GetComponent<EnemyMovement>();
            enemy = assistEnemy;
            return true;
        }

        // Nếu không có kẻ địch nào phù hợp
        if (_enemyTarget != null && !_isLockedByEnemy)
        {
            _enemyTarget = null;
            _currentEnemyManager = null;
            _currentEnemyMovement = null;
        }

        return false;
    }

    private EnemyManager FindEnemyTargetingTroopInRange()
    {
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        LayerMask mask = enemyLayer != -1 ? (1 << enemyLayer) : ~0;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 15f, mask);

        EnemyManager closestEnemy = null;
        float minDistance = Mathf.Infinity;

        foreach (var hit in hits)
        {
            EnemyManager enemy = hit.GetComponent<EnemyManager>();
            if (enemy == null || enemy.IsEnemyDead) continue;

            // Kiểm tra xem enemy có đang target vào Troop không
            if (enemy.HasTarget && enemy.PlayerTarget != null)
            {
                TroopManager targetedTroop = enemy.PlayerTarget.GetComponent<TroopManager>();
                // Target phải là Troop (và không phải chính Hero này)
                if (targetedTroop != null && targetedTroop != this)
                {
                    // Kiểm tra Hero có nằm trong range target (DetectionRange) của enemy đó không
                    float distanceToEnemy = Vector2.Distance(transform.position, enemy.transform.position);
                    if (distanceToEnemy <= enemy.DetectionRange)
                    {
                        if (distanceToEnemy < minDistance)
                        {
                            minDistance = distanceToEnemy;
                            closestEnemy = enemy;
                        }
                    }
                }
            }
        }

        return closestEnemy;
    }
}
