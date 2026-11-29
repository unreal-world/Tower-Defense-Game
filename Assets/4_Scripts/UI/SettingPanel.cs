using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BaseUIPanel
{
    [Header("Setting Controls")]
    [SerializeField] private Button _closeBtn;

    private void Awake()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }
    }
}
