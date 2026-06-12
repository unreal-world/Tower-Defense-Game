using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDPanel : BaseUIPanel
{
    [Header("In-Game HUD References")]
    [SerializeField] private TextMeshProUGUI _currencyText;
    [SerializeField] private TextMeshProUGUI _levelHealthText;
    [SerializeField] private UnitStatsBoard _unitStatsBoard;




    private void OnEnable()
    {
        LevelManager.OnCurrencyChanged += UpdateCurrencyText;
        LevelManager.OnHealthChanged += UpdateLevelHealthText;
    }

    private void OnDisable()
    {
        LevelManager.OnCurrencyChanged -= UpdateCurrencyText;
        LevelManager.OnHealthChanged -= UpdateLevelHealthText;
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
