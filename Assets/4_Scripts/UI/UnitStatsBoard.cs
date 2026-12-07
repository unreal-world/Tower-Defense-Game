using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UnitStatsBoard : MonoBehaviour
{
    [Header("Visual Container")]
    [SerializeField] private GameObject _boardContainer;
    [SerializeField] private Button _closeBtn;
    [SerializeField] private Image _unitAvatarImage;

    [Header("General Stats Texts")]
    [SerializeField] private TextMeshProUGUI _unitNameText;
    [SerializeField] private TextMeshProUGUI _unitTypeText;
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

    private void Awake()
    {
        if (_closeBtn == null && _boardContainer != null)
        {
            Transform closeTrans = _boardContainer.transform.Find("CloseBtn");
            if (closeTrans != null)
                _closeBtn = closeTrans.GetComponent<Button>();
        }

        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(CloseStatsBoard);
        }
    }

    private void OnEnable()
    {
        SelectionManager.OnSelectionChanged += HandleSelectionChanged;
        HeroManager.OnHeroStatsChanged += HandleHeroStatsChanged;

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
        HeroManager.OnHeroStatsChanged -= HandleHeroStatsChanged;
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

    private void HandleHeroStatsChanged(HeroManager hero)
    {
        if (_currentUnit != null && ReferenceEquals(_currentUnit, hero))
        {
            UpdateStaticStats();
        }
    }

    private void UpdateStaticStats()
    {
        if (_currentUnit == null) return;

        // Name and Type
        if (_unitNameText != null)
        {
            string name = _currentUnit.GetName();
            string typeStr = _currentUnit.GetUnitType();

            if (_unitTypeText != null)
            {
                _unitNameText.text = name;
                if (!string.IsNullOrEmpty(typeStr))
                {
                    _unitTypeText.gameObject.SetActive(true);
                    _unitTypeText.text = $"EnemyType: {typeStr}";
                }
                else
                {
                    _unitTypeText.gameObject.SetActive(false);
                }
            }
            else
            {
                // Fallback: append type to name if no dedicated text field is assigned
                if (!string.IsNullOrEmpty(typeStr))
                {
                    _unitNameText.text = $"{name} ({typeStr})";
                }
                else
                {
                    _unitNameText.text = name;
                }
            }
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
                _damageTypeText.text = $"Dmg Type: {_currentUnit.GetDamageType()}";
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
                _attackSpeedText.text = $"Atk Speed: {speed:F2}";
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
                _attackRangeText.text = $"Atk Range: {range:F1}";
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
            if (physRes > 0f || _currentUnit.HasHP())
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
            if (magRes > 0f || _currentUnit.HasHP())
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

    public void CloseStatsBoard()
    {
        // Chỉ bỏ chọn trên SelectionManager và ẩn bảng chỉ số,
        // không gọi CancelUpgrade() trên BuildManager để giữ nguyên TowerUpgradeUI nếu đang mở
        if (SelectionManager.Instance != null)
        {
            SelectionManager.Instance.Deselect();
        }

        _currentUnit = null;
        HideStatsBoard();
    }

    private void HideStatsBoard()
    {
        if (_boardContainer != null)
        {
            _boardContainer.SetActive(false);
        }
    }
}
