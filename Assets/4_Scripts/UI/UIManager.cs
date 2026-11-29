using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Target Canvas (Auto-found if empty)")]
    [SerializeField] private Canvas _mainCanvas;

    [Header("Panel Prefabs")]
    [SerializeField] private GameObject _hudPanelPrefab;
    [SerializeField] private GameObject _equipmentPanelPrefab;
    [SerializeField] private GameObject _victoryPanelPrefab;
    [SerializeField] private GameObject _gameOverPanelPrefab;
    [SerializeField] private GameObject _settingPanelPrefab;
    [SerializeField] private GameObject _pausePanelPrefab;

    public GameObject EquipmentPanelPrefab => _equipmentPanelPrefab;

    private readonly Dictionary<PanelType, BaseUIPanel> _panelRegistry = new Dictionary<PanelType, BaseUIPanel>();
    private bool _isHoveringUI;

#if UNITY_EDITOR
    private void OnValidate()
    {
        AutoAssignPrefabsInEditor();
    }

    private void AutoAssignPrefabsInEditor()
    {
        if (_hudPanelPrefab == null)
            _hudPanelPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/HUDPanel.prefab");
        if (_equipmentPanelPrefab == null)
            _equipmentPanelPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/EquipmentPanel.prefab");
        if (_victoryPanelPrefab == null)
            _victoryPanelPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/VictoryPanel.prefab");
        if (_gameOverPanelPrefab == null)
            _gameOverPanelPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/GameOverPanel.prefab");
        if (_settingPanelPrefab == null)
            _settingPanelPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/SettingPanel.prefab");
        if (_pausePanelPrefab == null)
            _pausePanelPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/1_Prefabs/Panels/PausePanel.prefab");
    }
#endif

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

#if UNITY_EDITOR
        AutoAssignPrefabsInEditor();
#endif

        foreach (var scenePanel in FindObjectsOfType<BaseUIPanel>(true))
        {
            if (scenePanel != null && scenePanel.gameObject.scene.IsValid())
                Destroy(scenePanel.gameObject);
        }

        ShowPanel(PanelType.InGameHUD);
    }

    private void OnEnable()
    {
        LevelManager.OnGameOver += HandleGameOver;
        LevelManager.OnVictory += HandleVictory;
    }

    private void OnDisable()
    {
        LevelManager.OnGameOver -= HandleGameOver;
        LevelManager.OnVictory -= HandleVictory;
    }

    private void HandleGameOver() => ShowPanel(PanelType.GameOver);

    private void HandleVictory() => ShowPanel(PanelType.Victory);

    public void ShowPanel(PanelType type)
    {
        if (!_panelRegistry.TryGetValue(type, out var panel) || panel == null)
        {
            panel = SpawnPanelFromPrefab(type);
        }

        if (panel == null)
        {
            Debug.LogWarning($"Không tìm thấy Prefab cho PanelType: {type}");
            return;
        }

        if (type != PanelType.InGameHUD)
        {
            panel.transform.SetAsLastSibling();
        }

        panel.ShowPanel();
    }

    public void HidePanel(PanelType type)
    {
        if (_panelRegistry.TryGetValue(type, out var panel) && panel != null)
        {
            panel.HidePanel();
        }
    }

    private BaseUIPanel SpawnPanelFromPrefab(PanelType type)
    {
        GameObject prefab = GetPrefabForPanelType(type);
        if (prefab == null) return null;

        Canvas targetCanvas = FindTargetCanvas();
        Transform parent = targetCanvas != null ? targetCanvas.transform : null;

        GameObject instance = Instantiate(prefab, parent, false);
        instance.name = prefab.name;

        BaseUIPanel panel = instance.GetComponent<BaseUIPanel>();
        if (panel != null)
        {
            _panelRegistry[type] = panel;
        }

        return panel;
    }

    private GameObject GetPrefabForPanelType(PanelType type)
    {
        switch (type)
        {
            case PanelType.InGameHUD: return _hudPanelPrefab;
            case PanelType.Equipment: return _equipmentPanelPrefab;
            case PanelType.Victory:   return _victoryPanelPrefab;
            case PanelType.GameOver:  return _gameOverPanelPrefab;
            case PanelType.Settings:  return _settingPanelPrefab;
            case PanelType.Pause:     return _pausePanelPrefab;
            default:                  return null;
        }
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

    public void SetHoveringState(bool state)
    {
        _isHoveringUI = state;
    }

    public bool IsHoveringUI()
    {
        if (_isHoveringUI) return true;
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
