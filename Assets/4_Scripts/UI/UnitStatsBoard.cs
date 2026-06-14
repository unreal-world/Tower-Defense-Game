using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UnitStatsBoard : MonoBehaviour
{
    [Header("Visual Container")]
    [SerializeField] private GameObject _boardContainer;
    [SerializeField] private Image _unitAvatarImage;

    [Header("General Stats Texts")]
    [SerializeField] private TextMeshProUGUI _unitNameText;
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private TextMeshProUGUI _damageText;
    [SerializeField] private TextMeshProUGUI _damageTypeText;
    [SerializeField] private TextMeshProUGUI _attackSpeedText;
    [SerializeField] private TextMeshProUGUI _attackRangeText;

    [Header("Resistances")]
    [SerializeField] private TextMeshProUGUI _physicalResistanceText;
    [SerializeField] private TextMeshProUGUI _magicResistanceText;

    [Header("Crit Stats")]
    [SerializeField] private TextMeshProUGUI _critRateText;
    [SerializeField] private TextMeshProUGUI _critDamageText;

    private IStatsProvider _currentUnit;

    private void OnEnable()
    {
        SelectionManager.OnSelectionChanged += HandleSelectionChanged;

        if (SelectionManager.Instance != null)
        {
            HandleSelectionChanged(SelectionManager.Instance.SelectedUnit);
        }
        else
        {
            HideStatsBoard();
        }
    }

    private void OnDisable()
    {
        SelectionManager.OnSelectionChanged -= HandleSelectionChanged;
    }

    private void Update()
    {
        if (_currentUnit == null)
            return;

        // Dynamic stats update (e.g. real-time HP: 120/150)
        if (_currentUnit.HasHP())
        {
            if (_hpText != null)
            {
                _hpText.gameObject.SetActive(true);
                float currentHp = _currentUnit.GetCurrentHP();
                float maxHp = _currentUnit.GetMaxHP();
                _hpText.text = $"HP: {Mathf.RoundToInt(currentHp)} / {Mathf.RoundToInt(maxHp)}";
            }
        }
        else
        {
            if (_hpText != null)
            {
                _hpText.gameObject.SetActive(false);
            }
        }
    }

    private void HandleSelectionChanged(IStatsProvider selectedUnit)
    {
        _currentUnit = selectedUnit;

        if (_currentUnit == null)
        {
            HideStatsBoard();
        }
        else
        {
            ShowStatsBoard();
            UpdateStaticStats();
        }
    }

    private void UpdateStaticStats()
    {
        if (_currentUnit == null) return;

        // Name
        if (_unitNameText != null)
        {
            _unitNameText.text = _currentUnit.GetName();
        }

        // Avatar
        if (_unitAvatarImage != null)
        {
            Sprite avatar = _currentUnit.GetAvatar();
            if (avatar != null)
            {
                _unitAvatarImage.gameObject.SetActive(true);
                _unitAvatarImage.sprite = avatar;
            }
            else
            {
                _unitAvatarImage.gameObject.SetActive(false);
            }
        }

        // HP Initial Setup
        bool hasHp = _currentUnit.HasHP();
        if (_hpText != null)
        {
            _hpText.gameObject.SetActive(hasHp);
            if (hasHp)
            {
                float currentHp = _currentUnit.GetCurrentHP();
                float maxHp = _currentUnit.GetMaxHP();
                _hpText.text = $"HP: {Mathf.RoundToInt(currentHp)} / {Mathf.RoundToInt(maxHp)}";
            }
        }

        // Damage
        if (_damageText != null)
        {
            float minDmg = _currentUnit.GetMinDamage();
            float maxDmg = _currentUnit.GetMaxDamage();
            if (minDmg > 0f || maxDmg > 0f)
            {
                _damageText.gameObject.SetActive(true);
                _damageText.text = $"Damage: {minDmg:F0} - {maxDmg:F0}";
            }
            else
            {
                _damageText.gameObject.SetActive(false);
            }
        }

        // Damage Type
        if (_damageTypeText != null)
        {
            float minDmg = _currentUnit.GetMinDamage();
            float maxDmg = _currentUnit.GetMaxDamage();
            if (minDmg > 0f || maxDmg > 0f)
            {
                _damageTypeText.gameObject.SetActive(true);
                _damageTypeText.text = $"Type: {_currentUnit.GetDamageType()}";
            }
            else
            {
                _damageTypeText.gameObject.SetActive(false);
            }
        }

        // Attack Speed
        if (_attackSpeedText != null)
        {
            float speed = _currentUnit.GetAttackSpeed();
            if (speed > 0f)
            {
                _attackSpeedText.gameObject.SetActive(true);
                _attackSpeedText.text = $"Speed: {speed:F2}/s";
            }
            else
            {
                _attackSpeedText.gameObject.SetActive(false);
            }
        }

        // Attack Range
        if (_attackRangeText != null)
        {
            float range = _currentUnit.GetAttackRange();
            if (range > 0f)
            {
                _attackRangeText.gameObject.SetActive(true);
                _attackRangeText.text = $"Range: {range:F1}";
            }
            else
            {
                _attackRangeText.gameObject.SetActive(false);
            }
        }

        // Resistances
        float physRes = _currentUnit.GetPhysicalResistance();
        float magRes = _currentUnit.GetMagicResistance();

        if (_physicalResistanceText != null)
        {
            if (physRes > 0f)
            {
                _physicalResistanceText.gameObject.SetActive(true);
                _physicalResistanceText.text = $"Phys Res: {physRes:F0}%";
            }
            else
            {
                _physicalResistanceText.gameObject.SetActive(false);
            }
        }

        if (_magicResistanceText != null)
        {
            if (magRes > 0f)
            {
                _magicResistanceText.gameObject.SetActive(true);
                _magicResistanceText.text = $"Magic Res: {magRes:F0}%";
            }
            else
            {
                _magicResistanceText.gameObject.SetActive(false);
            }
        }

        // Crit stats
        float critRate = _currentUnit.GetCritRate();
        float critDmg = _currentUnit.GetCritDamage();

        if (_critRateText != null)
        {
            if (critRate > 0f)
            {
                _critRateText.gameObject.SetActive(true);
                _critRateText.text = $"Crit Rate: {critRate:F0}%";
            }
            else
            {
                _critRateText.gameObject.SetActive(false);
            }
        }

        if (_critDamageText != null)
        {
            if (critRate > 0f)
            {
                _critDamageText.gameObject.SetActive(true);
                _critDamageText.text = $"Crit Dmg: {critDmg:F0}%";
            }
            else
            {
                _critDamageText.gameObject.SetActive(false);
            }
        }
    }

    private void ShowStatsBoard()
    {
        if (_boardContainer != null)
        {
            _boardContainer.SetActive(true);
        }
    }

    private void HideStatsBoard()
    {
        if (_boardContainer != null)
        {
            _boardContainer.SetActive(false);
        }
    }
}
