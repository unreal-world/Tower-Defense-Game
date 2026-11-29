using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDPanel : BaseUIPanel
{
    [Header("In-Game HUD References")]
    [SerializeField] private TextMeshProUGUI _currencyText;
    [SerializeField] private TextMeshProUGUI _levelHealthText;
    [SerializeField] private Button _equipmentBtn;

    private void Start()
    {
        if (_equipmentBtn != null)
        {
            _equipmentBtn.onClick.AddListener(OpenEquipmentPanel);
        }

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
        {
            UIManager.Instance.ShowPanel(PanelType.Equipment);
        }
    }

    private void HideEquipmentButton()
    {
        if (_equipmentBtn != null)
        {
            _equipmentBtn.gameObject.SetActive(false);
        }
    }

    private void UpdateCurrencyText(int currency)
    {
        if (_currencyText != null)
        {
            _currencyText.text = $"Currency: {currency}";
        }
    }

    private void UpdateLevelHealthText(int health)
    {
        if (_levelHealthText != null)
        {
            _levelHealthText.text = $"Level Health: {health}";
        }
    }
}
