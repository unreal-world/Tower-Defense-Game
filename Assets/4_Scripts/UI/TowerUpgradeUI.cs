using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerUpgradeUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button _upgradeBtn;
    [SerializeField] private Button _sellBtn;
    [SerializeField] private Button _rallyBtn;

    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI _upgradePriceText;
    [SerializeField] private TextMeshProUGUI _sellPriceText;

    private BaseTower _currentTower;
    private Canvas _canvas;
    private bool _listenersBound = false;

    public BaseTower CurrentTower => _currentTower;

    private void Awake()
    {
        EnsureReferences();
        BindListeners();
    }

    private void OnEnable()
    {
        EnsureReferences();
        BindListeners();

        LevelManager.OnCurrencyChanged += HandleCurrencyChanged;
        LevelManager.OnFirstWaveStarted += HandleFirstWaveStarted;
    }

    private void OnDisable()
    {
        LevelManager.OnCurrencyChanged -= HandleCurrencyChanged;
        LevelManager.OnFirstWaveStarted -= HandleFirstWaveStarted;
    }

    private void EnsureReferences()
    {
        if (_canvas == null)
            _canvas = GetComponent<Canvas>();

        if (_canvas != null && _canvas.renderMode == RenderMode.WorldSpace && _canvas.worldCamera == null)
            _canvas.worldCamera = Camera.main;

        if (_upgradeBtn == null)
        {
            Transform upgradeTrans = transform.Find("UpgradeBtn");
            if (upgradeTrans != null)
                _upgradeBtn = upgradeTrans.GetComponent<Button>();
        }

        if (_sellBtn == null)
        {
            Transform sellTrans = transform.Find("SellBtn");
            if (sellTrans != null)
                _sellBtn = sellTrans.GetComponent<Button>();
        }

        if (_rallyBtn == null)
        {
            Transform rallyTrans = transform.Find("RallyBtn");
            if (rallyTrans != null)
                _rallyBtn = rallyTrans.GetComponent<Button>();
        }

        if (_upgradePriceText == null && _upgradeBtn != null)
        {
            Transform priceTrans = _upgradeBtn.transform.Find("UpgradePriceTxt");
            if (priceTrans != null)
                _upgradePriceText = priceTrans.GetComponent<TextMeshProUGUI>();
            else
                _upgradePriceText = _upgradeBtn.GetComponentInChildren<TextMeshProUGUI>(true);
        }

        if (_sellPriceText == null && _sellBtn != null)
        {
            Transform priceTrans = _sellBtn.transform.Find("SellPriceTxt");
            if (priceTrans != null)
                _sellPriceText = priceTrans.GetComponent<TextMeshProUGUI>();
            else
                _sellPriceText = _sellBtn.GetComponentInChildren<TextMeshProUGUI>(true);
        }
    }

    private void BindListeners()
    {
        if (_listenersBound) return;
        _listenersBound = true;

        if (_upgradeBtn != null)
            _upgradeBtn.onClick.AddListener(OnUpgradeClicked);

        if (_sellBtn != null)
            _sellBtn.onClick.AddListener(OnSellClicked);

        if (_rallyBtn != null)
            _rallyBtn.onClick.AddListener(OnRallyClicked);
    }

    public void ShowForTower(BaseTower tower)
    {
        if (tower == null)
        {
            Hide();
            return;
        }

        EnsureReferences();
        BindListeners();

        _currentTower = tower;
        transform.position = tower.transform.position;
        gameObject.SetActive(true);

        RefreshUI();
    }

    public void Hide()
    {
        _currentTower = null;

        if (gameObject.activeSelf)
            gameObject.SetActive(false);

        if (UIManager.Instance != null)
            UIManager.Instance.SetHoveringState(false);
    }

    public void RefreshUI()
    {
        if (_currentTower == null) return;

        // Upgrade Button & Price
        if (_upgradeBtn != null)
        {
            if (!_currentTower.CanUpgrade)
            {
                _upgradeBtn.interactable = false;
                if (_upgradePriceText != null)
                    _upgradePriceText.text = "MAX";
            }
            else
            {
                int upgradeCost = _currentTower.UpgradeCost;
                if (_upgradePriceText != null)
                    _upgradePriceText.text = upgradeCost.ToString();

                bool canAfford = LevelManager.Instance == null || LevelManager.Instance.currency >= upgradeCost;
                _upgradeBtn.interactable = canAfford;
            }
        }

        // Sell Button & Refund Price
        if (_sellBtn != null)
        {
            _sellBtn.interactable = true;
            if (_sellPriceText != null)
                _sellPriceText.text = _currentTower.GetSellRefund().ToString();
        }

        // Rally Button (chỉ hiện với GuardianTower)
        if (_rallyBtn != null)
        {
            bool isGuardian = _currentTower is GuardianTower;
            _rallyBtn.gameObject.SetActive(isGuardian);
        }
    }

    private void HandleCurrencyChanged(int _)
    {
        RefreshUI();
    }

    private void HandleFirstWaveStarted()
    {
        RefreshUI();
    }

    private void OnUpgradeClicked()
    {
        if (_currentTower != null)
            _currentTower.UpgradeTower();
    }

    private void OnSellClicked()
    {
        if (_currentTower != null)
            _currentTower.SellTower();
    }

    private void OnRallyClicked()
    {
        if (_currentTower is GuardianTower guardianTower)
            guardianTower.EnableSetRallyPointMode();
    }
}
