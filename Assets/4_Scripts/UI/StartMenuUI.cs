using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenuUI : MonoBehaviour
{
    [Header("Target Canvas (Auto-found if empty)")]
    [SerializeField] private Canvas _mainCanvas;

    [Header("Buttons")]
    [SerializeField] private Button _startBtn;
    [SerializeField] private Button _settingBtn;
    [SerializeField] private Button _quitGameBtn;

    [Header("Panel Prefabs (Loaded via Code)")]
    [SerializeField] private GameObject _settingPanelPrefab;

    [Header("Scene Names")]
    [SerializeField] private string _homeSceneName = "Home";

    private GameObject _settingPanelInstance;

#if UNITY_EDITOR
    private void OnValidate()
    {
        AutoAssignPrefabsInEditor();
    }

    private void AutoAssignPrefabsInEditor()
    {
        if (_settingPanelPrefab == null)
            _settingPanelPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/SettingPanel.prefab");
    }
#endif

    private void Awake()
    {
#if UNITY_EDITOR
        AutoAssignPrefabsInEditor();
#endif
    }

    private void Start()
    {
        if (_startBtn != null)
            _startBtn.onClick.AddListener(StartGame);

        if (_settingBtn == null)
        {
            GameObject settingObj = GameObject.Find("SettingBtn");
            if (settingObj != null)
                _settingBtn = settingObj.GetComponent<Button>();
        }

        if (_settingBtn != null)
            _settingBtn.onClick.AddListener(OpenSetting);

        if (_quitGameBtn != null)
            _quitGameBtn.onClick.AddListener(QuitGame);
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
        if (_settingPanelInstance == null && _settingPanelPrefab != null)
        {
            Canvas targetCanvas = FindTargetCanvas();
            Transform parent = targetCanvas != null ? targetCanvas.transform : null;

            _settingPanelInstance = Instantiate(_settingPanelPrefab, parent, false);
            _settingPanelInstance.name = _settingPanelPrefab.name;
        }

        if (_settingPanelInstance == null) return;

        _settingPanelInstance.transform.SetAsLastSibling();

        BaseUIPanel uiPanel = _settingPanelInstance.GetComponent<BaseUIPanel>();
        if (uiPanel != null)
            uiPanel.ShowPanel();
        else
            _settingPanelInstance.SetActive(true);
    }

    private Canvas FindTargetCanvas()
    {
        if (_mainCanvas != null) return _mainCanvas;

        Canvas[] canvases = FindObjectsOfType<Canvas>(true);
        foreach (var c in canvases)
        {
            if (c == null || !c.gameObject.scene.IsValid()) continue;
            if (c.GetComponentInParent<SceneTransitionManager>() != null) continue;
            if (c.renderMode == RenderMode.WorldSpace) continue;

            _mainCanvas = c.rootCanvas != null ? c.rootCanvas : c;
            return _mainCanvas;
        }

        return null;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
