using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HomeMenuUI : MonoBehaviour
{
    [Header("Target Canvas (Auto-found if empty)")]
    [SerializeField] private Canvas _mainCanvas;

    [Header("Buttons")]
    [SerializeField] private Button _settingBtn;
    [SerializeField] private Button _shopBtn;
    [SerializeField] private Button _heroesBtn;
    [SerializeField] private Button _mapBtn;
    [SerializeField] private Button _backBtn;

    [Header("Panel Prefabs (Loaded via Code)")]
    [SerializeField] private GameObject _settingPanelPrefab;
    [SerializeField] private GameObject _equipmentPanelPrefab;

    [Header("Panels in Scene")]
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private GameObject _mapPanel;

    [Header("Scene Names")]
    [SerializeField] private string _startSceneName = "Start";

    private GameObject _settingPanelInstance;
    private GameObject _equipmentPanelInstance;

#if UNITY_EDITOR
    private void OnValidate()
    {
        AutoAssignPrefabsInEditor();
    }

    private void AutoAssignPrefabsInEditor()
    {
        if (_settingPanelPrefab == null)
            _settingPanelPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/SettingPanel.prefab");
        if (_equipmentPanelPrefab == null)
            _equipmentPanelPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/EquipmentPanel.prefab");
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
        if (_settingBtn == null)
        {
            GameObject settingObj = GameObject.Find("SettingBtn");
            if (settingObj != null)
                _settingBtn = settingObj.GetComponent<Button>();
        }

        if (_settingBtn != null)
            _settingBtn.onClick.AddListener(OpenSetting);

        if (_shopBtn != null)
            _shopBtn.onClick.AddListener(() => OpenPanel(_shopPanel));

        if (_heroesBtn != null)
            _heroesBtn.onClick.AddListener(OpenEquipment);

        if (_mapBtn != null)
            _mapBtn.onClick.AddListener(() => OpenPanel(_mapPanel));

        if (_backBtn != null)
            _backBtn.onClick.AddListener(BackToStart);
    }

    public void OpenSetting()
    {
        if (_settingPanelInstance == null && _settingPanelPrefab != null)
        {
            _settingPanelInstance = SpawnPanelFromPrefab(_settingPanelPrefab);
        }
        OpenPanel(_settingPanelInstance);
    }

    public void OpenEquipment()
    {
        if (_equipmentPanelInstance == null && _equipmentPanelPrefab != null)
        {
            _equipmentPanelInstance = SpawnPanelFromPrefab(_equipmentPanelPrefab);
        }
        OpenPanel(_equipmentPanelInstance);
    }

    public void BackToStart()
    {
        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.LoadScene(_startSceneName);
        else
            SceneManager.LoadScene(_startSceneName);
    }

    private GameObject SpawnPanelFromPrefab(GameObject prefab)
    {
        if (prefab == null) return null;

        Canvas targetCanvas = FindTargetCanvas();
        Transform parent = targetCanvas != null ? targetCanvas.transform : null;

        GameObject instance = Instantiate(prefab, parent, false);
        instance.name = prefab.name;

        return instance;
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

    private void OpenPanel(GameObject panel)
    {
        if (panel == null) return;

        ClosePanel(_settingPanelInstance);
        ClosePanel(_shopPanel);
        ClosePanel(_equipmentPanelInstance);
        ClosePanel(_mapPanel);

        panel.transform.SetAsLastSibling();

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
