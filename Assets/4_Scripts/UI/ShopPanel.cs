using UnityEngine;
using UnityEngine.UI;

public class ShopPanel : BaseUIPanel
{
    [SerializeField] private Button _closeBtn;

    private void Start()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }
    }
}

