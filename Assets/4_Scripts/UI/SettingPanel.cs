using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BaseUIPanel
{
    [Header("Setting Controls")]
    [SerializeField] private Button _closeBtn;

    private void Awake()
    {
        if (_closeBtn == null)
        {
            _closeBtn = FindButtonByName("CloseBtn") ?? FindButtonByName("BackBtn");
        }
    }

    private void Start()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }
    }

    private Button FindButtonByName(string buttonName)
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);
        foreach (var btn in buttons)
        {
            if (btn.gameObject.name == buttonName)
            {
                return btn;
            }
        }
        return null;
    }
}

