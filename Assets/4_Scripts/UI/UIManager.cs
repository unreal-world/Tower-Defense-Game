using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("All Panels in Scene")]
    [SerializeField] private List<BaseUIPanel> _allPanels;

    [Header("Panel Shortcut Buttons")]
    [SerializeField] private Button _openEquipmentBtn;

    private Dictionary<PanelType, BaseUIPanel> _panelRegistry = new Dictionary<PanelType, BaseUIPanel>();
    private Stack<BaseUIPanel> _panelHistory = new Stack<BaseUIPanel>();

    private bool _isHoveringUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Đăng ký toàn bộ panels vào Registry Dictionary
        foreach (var panel in _allPanels)
        {
            if (panel != null)
            {
                _panelRegistry[panel.PanelType] = panel;

                // Mặc định ẩn tất cả panels khi bắt đầu game (trừ InGameHUD)
                if (panel.PanelType != PanelType.InGameHUD)
                {
                    panel.HidePanel();
                }
            }
        }
    }

    private void OnEnable()
    {
        LevelManager.OnGameOver += HandleGameOver;
        LevelManager.OnFirstWaveStarted += HandleFirstWaveStarted;
    }

    private void OnDisable()
    {
        LevelManager.OnGameOver -= HandleGameOver;
        LevelManager.OnFirstWaveStarted -= HandleFirstWaveStarted;
    }

    private void HandleFirstWaveStarted()
    {
        if (_openEquipmentBtn != null)
            _openEquipmentBtn.gameObject.SetActive(false);
    }

    private void HandleGameOver()
    {
        ShowPanel(PanelType.GameOver);
    }

    private void Start()
    {
        if (_openEquipmentBtn != null)
        {
            _openEquipmentBtn.onClick.AddListener(() => ShowPanel(PanelType.Equipment));
        }
    }

    public void ShowPanel(PanelType type, bool keepInHistory = true)
    {
        if (!_panelRegistry.TryGetValue(type, out var panel))
        {
            Debug.LogWarning($"Không tìm thấy Panel với Type: {type}");
            return;
        }

        panel.ShowPanel();

        if (keepInHistory)
        {
            _panelHistory.Push(panel);
        }
    }

    public void HidePanel(PanelType type)
    {
        if (_panelRegistry.TryGetValue(type, out var panel))
        {
            panel.HidePanel();
        }
    }

    public void SetHoveringState(bool state)
    {
        _isHoveringUI = state;
    }

    public bool IsHoveringUI()
    {
        if (_isHoveringUI) return true;

        if (EventSystem.current != null)
        {
            return EventSystem.current.IsPointerOverGameObject();
        }

        return false;
    }
}
