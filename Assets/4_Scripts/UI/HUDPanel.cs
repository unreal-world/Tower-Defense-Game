using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDPanel : BaseUIPanel
{
    [Header("In-Game HUD References")]
    [SerializeField] private TextMeshProUGUI _currencyText;
    [SerializeField] private TextMeshProUGUI _levelHealthText;
    [SerializeField] private Button _equipmentBtn;
    [SerializeField] private Button _settingBtn;
    [SerializeField] private Button _pauseBtn;

    private void Start()
    {
        if (_settingBtn == null)
        {
            Transform settingTrans = transform.Find("SettingBtn");
            if (settingTrans != null)
                _settingBtn = settingTrans.GetComponent<Button>();
        }

        if (_equipmentBtn != null)
            _equipmentBtn.onClick.AddListener(OpenEquipmentPanel);

        if (_settingBtn != null)
            _settingBtn.onClick.AddListener(OpenSettingPanel);

        if (_pauseBtn != null)
            _pauseBtn.onClick.AddListener(OpenPausePanel);

        SyncWithLevelManager();
    }

    private void OnEnable()
    {
        LevelManager.OnCurrencyChanged += UpdateCurrencyText;
        LevelManager.OnHealthChanged += UpdateLevelHealthText;
        LevelManager.OnFirstWaveStarted += HideEquipmentButton;
        SyncWithLevelManager();
    }

    private void OnDisable()
    {
        LevelManager.OnCurrencyChanged -= UpdateCurrencyText;
        LevelManager.OnHealthChanged -= UpdateLevelHealthText;
        LevelManager.OnFirstWaveStarted -= HideEquipmentButton;
    }

    private void SyncWithLevelManager()
    {
        if (LevelManager.Instance == null) return;

        UpdateCurrencyText(LevelManager.Instance.currency);
        UpdateLevelHealthText(LevelManager.Instance.LevelHealth);

        if (LevelManager.Instance.HasWaveStarted)
        {
            HideEquipmentButton();
        }
    }

    private void OpenEquipmentPanel()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ShowPanel(PanelType.Equipment);
    }

    private void OpenSettingPanel()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ShowPanel(PanelType.Settings);
    }

    private void OpenPausePanel()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.ShowPanel(PanelType.Pause);
    }

    private void HideEquipmentButton()
    {
        if (_equipmentBtn != null)
            _equipmentBtn.gameObject.SetActive(false);
    }

    private void UpdateCurrencyText(int currency)
    {
        if (_currencyText != null)
            _currencyText.text = $"Currency: {currency}";
    }

    private void UpdateLevelHealthText(int health)
    {
        if (_levelHealthText != null)
            _levelHealthText.text = $"Level Health: {health}";
    }
}
