using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button _settingBtn;
    [SerializeField] private Button _shopBtn;
    [SerializeField] private Button _heroesBtn;
    [SerializeField] private Button _mapBtn;

    [Header("Panels")]
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private GameObject _equipmentPanel;
    [SerializeField] private GameObject _mapPanel;

    [Header("Scene Names")]
    [SerializeField] private string _settingSceneName = "Setting";

    private void Start()
    {
        if (_settingBtn != null)
            _settingBtn.onClick.AddListener(OpenSetting);

        if (_shopBtn != null)
            _shopBtn.onClick.AddListener(() => OpenPanel(_shopPanel));

        if (_heroesBtn != null)
            _heroesBtn.onClick.AddListener(() => OpenPanel(_equipmentPanel));

        if (_mapBtn != null)
            _mapBtn.onClick.AddListener(() => OpenPanel(_mapPanel));
    }

    public void OpenSetting()
    {
        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.LoadScene(_settingSceneName);
        else
            SceneManager.LoadScene(_settingSceneName);
    }

    private void OpenPanel(GameObject panel)
    {
        if (panel == null) return;

        // Đóng các panel khác để tránh chồng lên nhau
        ClosePanel(_shopPanel);
        ClosePanel(_equipmentPanel);
        ClosePanel(_mapPanel);

        // Nếu panel có BaseUIPanel (vd: EquipmentPanel) thì gọi ShowPanel để chạy logic riêng (cập nhật stats...)
        BaseUIPanel uiPanel = panel.GetComponent<BaseUIPanel>();
        if (uiPanel != null)
            uiPanel.ShowPanel();
        else
            panel.SetActive(true);
    }

    private void ClosePanel(GameObject panel)
    {
        if (panel == null || !panel.activeSelf) return;

        BaseUIPanel uiPanel = panel.GetComponent<BaseUIPanel>();
        if (uiPanel != null)
            uiPanel.HidePanel();
        else
            panel.SetActive(false);
    }
}

