using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button _startBtn;
    [SerializeField] private Button _settingBtn;
    [SerializeField] private Button _quitGameBtn;

    [Header("Scene Names")]
    [SerializeField] private string _homeSceneName = "Home";
    [SerializeField] private string _settingSceneName = "Setting";

    private void Awake()
    {
        // Tự động tìm Button nếu chưa kéo thả trong Inspector
        if (_startBtn == null)
            _startBtn = FindButtonByName("StartBtn");

        if (_settingBtn == null)
            _settingBtn = FindButtonByName("SettingBtn");

        if (_quitGameBtn == null)
            _quitGameBtn = FindButtonByName("QuitGameBtn");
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
        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.LoadScene(_settingSceneName);
        else
            SceneManager.LoadScene(_settingSceneName);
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

