using UnityEngine;
using UnityEngine.UI;

public abstract class BaseTower : MonoBehaviour
{
    [Header("Base Attributes")]
    [SerializeField] protected int _nextLvUpgradeCost = 100;
    [SerializeField] protected int _towerCostWhenSelling = 100; // Giá trị của tháp khi bán
    [SerializeField] protected float _towerRange = 3f;
    [SerializeField] protected DamageType _damageType;

    [Header("Base References")]
    [SerializeField] protected GameObject _rangeIndicator;
    [SerializeField] protected Button _upgradeBtn;
    [SerializeField] protected Button _sellBtn;
    [SerializeField] protected GameObject _towerCanvas;
    protected UpgradeTowerManager _upgradeTowerManager;
    protected PlaceForTower _placeForTower;

    public void SetPlaceForTower(PlaceForTower place)
    {
        _placeForTower = place;
    }

    protected virtual void Start()
    {
        _upgradeTowerManager = GetComponent<UpgradeTowerManager>();

        if (_rangeIndicator != null)
        {
            _rangeIndicator.transform.localScale = new Vector3(_towerRange * 2, _towerRange * 2, 1);
        }

        if (_upgradeBtn != null)
        {
            _upgradeBtn.onClick.AddListener(UpgradeTower);
        }

        if (_sellBtn != null)
        {
            _sellBtn.onClick.AddListener(SellTower);
        }
    }

    public virtual void SellTower()
    {
        // Nhận lại 80% giá trị
        int refundAmount = Mathf.FloorToInt(_towerCostWhenSelling * 0.8f);
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.IncreaseCurrency(refundAmount);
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
        if (_upgradeTowerManager == null)
        {
            Debug.LogError("UpgradeTowerManager không tìm thấy trên " + gameObject.name);
            return;
        }

        if (LevelManager.Instance != null && LevelManager.Instance.currency < _nextLvUpgradeCost)
            return;

        if (LevelManager.Instance != null)
            LevelManager.Instance.SpendCurrency(_nextLvUpgradeCost);

        CloseUpgradeUI();
        _upgradeTowerManager.UpgradeTower();
    }

    // Cho phép copy các trạng thái (Cooldown, Target...) từ tháp cũ sang tháp mới
    public virtual void TransferStateTo(BaseTower newTower)
    {
        // Có thể được override ở các class con
    }
}
