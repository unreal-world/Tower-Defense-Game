using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapPanel : BaseUIPanel
{
    [SerializeField] private Button _closeBtn;

    [Header("Map Selection")]
    [SerializeField] private Button _map01Btn;
    [SerializeField] private Button _playBtn;
    [SerializeField] private string _map01SceneName = "Map01";
    [SerializeField] private Color _selectedColor = Color.green;

    private Image _map01Image;
    private Color _map01DefaultColor;
    private string _selectedSceneName;

    private void Awake()
    {
        if (_map01Btn != null)
        {
            _map01Image = _map01Btn.GetComponent<Image>();
            if (_map01Image != null)
                _map01DefaultColor = _map01Image.color;
        }
    }

    private void Start()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }

        if (_map01Btn != null)
        {
            _map01Btn.onClick.AddListener(() => SelectMap(_map01SceneName));
        }

        if (_playBtn != null)
        {
            _playBtn.onClick.AddListener(PlaySelectedMap);
        }
    }

    private void OnEnable()
    {
        ResetSelection();
    }

    private void ResetSelection()
    {
        _selectedSceneName = null;

        if (_playBtn != null)
            _playBtn.gameObject.SetActive(false);

        if (_map01Image != null)
            _map01Image.color = _map01DefaultColor;
    }

    private void SelectMap(string sceneName)
    {
        _selectedSceneName = sceneName;

        if (_map01Image != null)
            _map01Image.color = _selectedColor;

        if (_playBtn != null)
            _playBtn.gameObject.SetActive(true);
    }

    private void PlaySelectedMap()
    {
        if (string.IsNullOrEmpty(_selectedSceneName)) return;

        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.LoadScene(_selectedSceneName);
        else
            SceneManager.LoadScene(_selectedSceneName);
    }
}
