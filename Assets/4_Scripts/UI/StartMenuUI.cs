using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button _startBtn;
    [SerializeField] private Button _settingBtn;
    [SerializeField] private Button _quitGameBtn;

    [Header("Panels")]
    [SerializeField] private GameObject _settingPanel;

    [Header("Scene Names")]
    [SerializeField] private string _homeSceneName = "Home";

    private void Awake()
    {
        // Tự động tìm Button nếu chưa kéo thả trong Inspector
        if (_startBtn == null)
            _startBtn = FindButtonByName("StartBtn");

        if (_settingBtn == null)
            _settingBtn = FindButtonByName("SettingBtn");

        if (_quitGameBtn == null)
            _quitGameBtn = FindButtonByName("QuitGameBtn");

        if (_settingPanel == null)
        {
            SettingPanel settingPanel = FindObjectOfType<SettingPanel>(true);
            if (settingPanel != null)
                _settingPanel = settingPanel.gameObject;
        }
    }

    private void Start()
    {
        if (_startBtn != null)
        {
            _startBtn.onClick.AddListener(StartGame);
        }

        if (_settingBtn != null)
        {
            _settingBtn.onClick.AddListener(OpenSetting);
        }

        if (_quitGameBtn != null)
        {
            _quitGameBtn.onClick.AddListener(QuitGame);
        }
    }

    public void StartGame()
    {
        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.LoadScene(_homeSceneName);
        else
            SceneManager.LoadScene(_homeSceneName);
    }

    public void OpenSetting()
    {
        if (_settingPanel == null) return;

        BaseUIPanel uiPanel = _settingPanel.GetComponent<BaseUIPanel>();
        if (uiPanel != null)
            uiPanel.ShowPanel();
        else
            _settingPanel.SetActive(true);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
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

