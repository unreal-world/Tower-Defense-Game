using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentPanel : BaseUIPanel
{
    [SerializeField] private Button _closeBtn;
    [SerializeField] private HeroStatsUI _heroStatsUI;

    private void Start()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }
    }

    public override void ShowPanel()
    {
        base.ShowPanel();

        if (_heroStatsUI != null)
        {
            _heroStatsUI.UpdateStats();
        }
    }
}
