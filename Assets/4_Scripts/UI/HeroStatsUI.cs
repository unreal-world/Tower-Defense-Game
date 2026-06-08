using UnityEngine;
using TMPro;

public class HeroStatsUI : MonoBehaviour
{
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

    public void UpdateStats()
    {
        // Tìm HeroManager kể cả khi GameObject của Hero đang bị ẩn (Deactive)
        HeroManager hero = FindObjectOfType<HeroManager>(true);

        if (hero == null)
        {
            Debug.LogWarning("Không tìm thấy HeroManager trong Scene để hiển thị chỉ số!");
            return;
        }

        TroopInfo stats = hero.ActiveStats;
        if (stats != null)
        {
            if (_heroNameText != null) _heroNameText.text = $"{stats.troopName}";
            if (_healthText != null) _healthText.text = $"HP: {Mathf.RoundToInt(stats.maxHealth)}";
            if (_damageText != null) _damageText.text = $"Damage: {stats.minDamage} - {stats.maxDamage}";
            if (_damageTypeText != null) _damageTypeText.text = $"{stats.damageType} Damage";
            if (_attackSpeedText != null) _attackSpeedText.text = $"Attack Speed: {stats.attackSpeed:F2}";
            if (_moveSpeedText != null) _moveSpeedText.text = $"Move Speed: {stats.moveSpeed}";
            if (_physicalResistanceText != null) _physicalResistanceText.text = $"Physical Resistance: {stats.physicalResistance}%";
            if (_magicResistanceText != null) _magicResistanceText.text = $"Magic Resistance: {stats.magicResistance}%";
            if (_critRateText != null) _critRateText.text = $"Crit Rate: {stats.critRate * 100f:F0}%";
            if (_critDamageText != null) _critDamageText.text = $"Crit Damage: {stats.critDamage * 100:F0}%";
        }
    }
}
