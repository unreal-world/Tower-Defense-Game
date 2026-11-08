using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class BaseTower : MonoBehaviour, IStatsProvider
{
    [Header("Tower Database")]
    [SerializeField] protected TowerDatabase _towerDatabase;
    [SerializeField] protected int _towerIndex = 0; // Index để lấy dữ liệu từ TowerDatabase

    protected virtual TowerInfo Stats
    {
        get
        {
            if (_towerDatabase == null || _towerIndex < 0 || _towerIndex >= _towerDatabase.towerList.Count)
                return null;
            return _towerDatabase.towerList[_towerIndex];
        }
    }

    public TowerInfo ActiveStats => Stats;

    [Header("Base References")]
    [SerializeField] protected GameObject _rangeIndicator;
    [SerializeField] protected Button _upgradeBtn;
    [SerializeField] protected Button _sellBtn;
    [SerializeField] protected GameObject _towerCanvas;
    [SerializeField] protected Sprite _towerAvatar;

    protected UpgradeTowerManager _upgradeTowerManager;
    protected PlaceForTower _placeForTower;

    public void SetPlaceForTower(PlaceForTower place)
    {
        _placeForTower = place;
    }

    protected virtual void Start()
    {
        _upgradeTowerManager = GetComponent<UpgradeTowerManager>();

        if (_rangeIndicator != null && Stats != null)
        {
            _rangeIndicator.transform.localScale = new Vector3(Stats.attackRange * 2, Stats.attackRange * 2, 1);
        }

        if (_upgradeBtn != null)
        {
            if (_upgradeTowerManager == null || !_upgradeTowerManager.HasNextLevel)
            {
                TextMeshProUGUI upgradeText = _upgradeBtn.GetComponentInChildren<TextMeshProUGUI>();
                if (upgradeText != null)
                {
                    upgradeText.text = "MAX";
                }
                _upgradeBtn.interactable = false;
            }
            else
            {
                _upgradeBtn.onClick.AddListener(UpgradeTower);
            }
        }

        if (_sellBtn != null)
        {
            _sellBtn.onClick.AddListener(SellTower);
        }
    }

    public virtual void SellTower()
    {
        if (LevelManager.Instance != null && Stats != null)
        {
            int refundCurrency = Stats.costWhenSelling;
            if (!LevelManager.Instance.HasWaveStarted)
            {
                refundCurrency = refundCurrency * 100 / 80;
            }
            LevelManager.Instance.IncreaseCurrency(refundCurrency);
        }

        CloseUpgradeUI();

        // Lấy PlaceForTower và reset nó
        if (_placeForTower != null)
        {
            _placeForTower.ClearTower();
        }
        else if (_upgradeTowerManager != null)
        {
            PlaceForTower place = _upgradeTowerManager.GetPlaceForTower();
            if (place != null)
            {
                place.ClearTower();
            }
        }

        Destroy(gameObject);
    }

    public virtual void OpenUpgradeUI()
    {
        if (_towerCanvas != null)
        {
            _towerCanvas.SetActive(true);
        }

        if (_rangeIndicator != null)
        {
            _rangeIndicator.SetActive(true);
        }
    }

    public virtual void CloseUpgradeUI()
    {
        if (_towerCanvas != null)
        {
            _towerCanvas.SetActive(false);
        }

        if (_rangeIndicator != null)
        {
            _rangeIndicator.SetActive(false);
        }

        if (UIManager.Instance != null)
            UIManager.Instance.SetHoveringState(false);

        if (BuildManager.Instance != null)
            BuildManager.Instance.ClearUpgradeUI(this);
    }

    public virtual void UpgradeTower()
    {
        if (_upgradeTowerManager == null || !_upgradeTowerManager.HasNextLevel)
        {
            return;
        }

        if (Stats == null) return;

        if (LevelManager.Instance != null && LevelManager.Instance.currency < Stats.nextLvUpgradeCost)
            return;

        if (LevelManager.Instance != null)
            LevelManager.Instance.SpendCurrency(Stats.nextLvUpgradeCost);

        CloseUpgradeUI();
        _upgradeTowerManager.UpgradeTower();
    }

    // Cho phép copy các trạng thái (Cooldown, Target...) từ tháp cũ sang tháp mới
    public virtual void TransferStateTo(BaseTower newTower)
    {
        // Có thể được override ở các class con
    }

    // IStatsProvider Implementation
    public virtual string GetName() => Stats != null ? Stats.towerName : "Tower";
    public virtual string GetUnitType() => null;
    public virtual Sprite GetAvatar() => _towerAvatar;
    public virtual bool HasHP() => false;
    public virtual float GetCurrentHP() => 0f;
    public virtual float GetMaxHP() => 0f;
    public virtual float GetMinDamage() => Stats != null ? Stats.minDamage : 0f;
    public virtual float GetMaxDamage() => Stats != null ? Stats.maxDamage : 0f;
    public virtual float GetAttackSpeed() => Stats != null ? Stats.attackSpeed : 0f;
    public virtual float GetAttackRange() => Stats != null ? Stats.attackRange : 0f;
    public virtual DamageType GetDamageType() => Stats != null ? Stats.damageType : DamageType.Physical;
    public virtual float GetPhysicalResistance() => 0f;
    public virtual float GetMagicResistance() => 0f;
    public virtual float GetCritRate() => Stats != null ? Stats.critRate : 0f;
    public virtual float GetCritDamage() => Stats != null ? Stats.critDamage : 0f;
    public virtual bool IsActive() => this != null;
}
