using UnityEngine;
using TMPro;

public class HeroStatsUI : MonoBehaviour
{
    [Header("Hero Data (Used when no HeroManager in Scene)")]
    [SerializeField] private HeroDatabase _heroDatabase;
    [SerializeField] private int _heroIndex = 0;

    [Header("Text Fields")]
    [SerializeField] private TextMeshProUGUI _heroNameText;
    [SerializeField] private TextMeshProUGUI _damageTypeText;
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private TextMeshProUGUI _damageText;
    [SerializeField] private TextMeshProUGUI _attackSpeedText;
    [SerializeField] private TextMeshProUGUI _moveSpeedText;
    [SerializeField] private TextMeshProUGUI _physicalResistanceText;
    [SerializeField] private TextMeshProUGUI _magicResistanceText;
    [SerializeField] private TextMeshProUGUI _critRateText;
    [SerializeField] private TextMeshProUGUI _critDamageText;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_heroDatabase == null)
            _heroDatabase = UnityEditor.AssetDatabase.LoadAssetAtPath<HeroDatabase>("Assets/7_ScriptableObjects/HeroDatabase.asset");
    }
#endif

    public void UpdateStats()
    {
        // Tìm HeroManager kể cả khi GameObject của Hero đang bị ẩn (Deactive)
        HeroManager hero = FindObjectOfType<HeroManager>(true);

        TroopInfo stats = hero != null
            ? hero.ActiveStats
            : GetStatsFromDatabaseAndEquipment();

        if (stats == null)
        {
            Debug.LogWarning("Không tìm thấy dữ liệu Hero (HeroManager hoặc HeroDatabase) để hiển thị chỉ số!");
            return;
        }

        if (_heroNameText != null) _heroNameText.text = $"{stats.troopName}";
        if (_healthText != null) _healthText.text = $"HP: {Mathf.RoundToInt(stats.maxHealth)}";
        if (_damageText != null) _damageText.text = $"Damage: {stats.minDamage} - {stats.maxDamage}";
        if (_damageTypeText != null) _damageTypeText.text = $"{stats.damageType} Damage";
        if (_attackSpeedText != null) _attackSpeedText.text = $"Attack Speed: {stats.attackSpeed:F2}";
        if (_moveSpeedText != null) _moveSpeedText.text = $"Move Speed: {stats.moveSpeed}";
        if (_physicalResistanceText != null) _physicalResistanceText.text = $"Physical Resistance: {stats.physicalResistance}%";
        if (_magicResistanceText != null) _magicResistanceText.text = $"Magic Resistance: {stats.magicResistance}%";
        if (_critRateText != null) _critRateText.text = $"Crit Rate: {stats.critRate:F0}%";
        if (_critDamageText != null) _critDamageText.text = $"Crit Damage: {stats.critDamage:F0}%";
    }

    private TroopInfo GetStatsFromDatabaseAndEquipment()
    {
        if (_heroDatabase == null)
        {
            HeroDatabase[] dbs = Resources.FindObjectsOfTypeAll<HeroDatabase>();
            if (dbs != null && dbs.Length > 0)
                _heroDatabase = dbs[0];
#if UNITY_EDITOR
            if (_heroDatabase == null)
                _heroDatabase = UnityEditor.AssetDatabase.LoadAssetAtPath<HeroDatabase>("Assets/7_ScriptableObjects/HeroDatabase.asset");
#endif
        }

        if (_heroDatabase == null || _heroIndex < 0 || _heroIndex >= _heroDatabase.heroList.Count)
            return null;

        HeroInfo baseHero = _heroDatabase.heroList[_heroIndex];
        TroopInfo stats = new TroopInfo
        {
            troopName = baseHero.heroName,
            minDamage = baseHero.minDamage,
            maxDamage = baseHero.maxDamage,
            attackSpeed = baseHero.attackSpeed,
            physicalResistance = baseHero.physicalResistance,
            magicResistance = baseHero.magicResistance,
            maxHealth = baseHero.maxHealth,
            critRate = baseHero.critRate,
            critDamage = baseHero.critDamage,
            moveSpeed = baseHero.moveSpeed,
            damageType = baseHero.damageType
        };

        EquipSlot[] equipSlots = FindObjectsOfType<EquipSlot>(true);
        if (equipSlots != null && equipSlots.Length > 0)
        {
            foreach (var slot in equipSlots)
            {
                DraggableItem item = slot.GetComponentInChildren<DraggableItem>(true);
                if (item != null && item.ItemInfo != null)
                {
                    item.ItemInfo.ApplyBonus(stats);
                }
            }
        }
        else
        {
            EquipmentPanel.ApplySavedEquippedBonuses(stats);
        }

        return stats;
    }
}
