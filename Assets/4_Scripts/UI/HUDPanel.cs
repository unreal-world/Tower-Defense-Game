using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDPanel : BaseUIPanel
{
    [Header("In-Game HUD References")]
    [SerializeField] private TextMeshProUGUI _currencyText;
    [SerializeField] private TextMeshProUGUI _levelHealthText;
    [SerializeField] private TextMeshProUGUI _waveText;
    [SerializeField] private Button _equipmentBtn;
    [SerializeField] private Button _settingBtn;
    [SerializeField] private Button _pauseBtn;

    private void Start()
    {
        EnsureReferences();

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
        EnsureReferences();
        LevelManager.OnCurrencyChanged += UpdateCurrencyText;
        LevelManager.OnHealthChanged += UpdateLevelHealthText;
        LevelManager.OnFirstWaveStarted += HideEquipmentButton;
        EnemySpawner.OnWaveChanged += UpdateWaveText;
        SyncWithLevelManager();
    }

    private void OnDisable()
    {
        LevelManager.OnCurrencyChanged -= UpdateCurrencyText;
        LevelManager.OnHealthChanged -= UpdateLevelHealthText;
        LevelManager.OnFirstWaveStarted -= HideEquipmentButton;
        EnemySpawner.OnWaveChanged -= UpdateWaveText;
    }

    private void EnsureReferences()
    {
        if (_settingBtn == null)
        {
            Transform settingTrans = transform.Find("SettingBtn");
            if (settingTrans != null)
                _settingBtn = settingTrans.GetComponent<Button>();
        }

        if (_waveText == null)
        {
            Transform waveTrans = transform.Find("WaveTxt");
            if (waveTrans != null)
                _waveText = waveTrans.GetComponent<TextMeshProUGUI>();
        }
    }

    private void SyncWithLevelManager()
    {
        SyncWaveText();

        if (LevelManager.Instance == null) return;

        UpdateCurrencyText(LevelManager.Instance.currency);
        UpdateLevelHealthText(LevelManager.Instance.LevelHealth);

        if (LevelManager.Instance.HasWaveStarted)
        {
            HideEquipmentButton();
        }
    }

    private void SyncWaveText()
    {
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null)
        {
            UpdateWaveText(spawner.CurrentWaveNumber, spawner.TotalWaves);
        }
        else
        {
            UpdateWaveText(0, 0);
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
            _currencyText.text = $"{currency}";
    }

    private void UpdateLevelHealthText(int health)
    {
        if (_levelHealthText != null)
            _levelHealthText.text = $"{health}";
    }

    private void UpdateWaveText(int currentWave, int maxWave)
    {
        if (_waveText == null) return;

        if (currentWave <= 0 || maxWave <= 0)
        {
            _waveText.text = string.Empty;
            _waveText.gameObject.SetActive(false);
            return;
        }

        if (!_waveText.gameObject.activeSelf)
            _waveText.gameObject.SetActive(true);

        _waveText.text = $"{currentWave}/{maxWave}";
    }
}
