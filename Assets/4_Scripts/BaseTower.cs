using UnityEngine;
using UnityEngine.UI;

public abstract class BaseTower : MonoBehaviour
{
    [Header("Base Tower UI")]
    [SerializeField] protected GameObject _upgradeUI;
    [SerializeField] protected Button _upgradeBtn;
    [SerializeField] protected int _baseUpgradeCost = 100;

    protected UpgradeTowerManager _upgradeTowerManager;

    protected virtual void Start()
    {
        _upgradeTowerManager = GetComponent<UpgradeTowerManager>();
        
        if (_upgradeBtn != null)
        {
            _upgradeBtn.onClick.AddListener(UpgradeTower);
        }
    }

    public virtual void OpenUpgradeUI()
    {
        if (_upgradeUI != null)
            _upgradeUI.SetActive(true);
    }

    public virtual void CloseUpgradeUI()
    {
        if (_upgradeUI != null)
            _upgradeUI.SetActive(false);
            
        if (UIManager.Instance != null)
            UIManager.Instance.SetHoveringState(false);
    }

    public virtual void UpgradeTower()
    {
        if (_upgradeTowerManager == null)
        {
            Debug.LogError("UpgradeTowerManager không tìm thấy trên " + gameObject.name);
            return;
        }

        if (LevelManager.Instance != null && LevelManager.Instance.currency < _baseUpgradeCost)
            return;

        if (LevelManager.Instance != null)
            LevelManager.Instance.SpendCurrency(_baseUpgradeCost);
            
        CloseUpgradeUI();
        _upgradeTowerManager.UpgradeTower();
    }

    // Cho phép copy các trạng thái (Cooldown, Target...) từ tháp cũ sang tháp mới
    public virtual void TransferStateTo(BaseTower newTower)
    {
        // Có thể được override ở các class con
    }
}
