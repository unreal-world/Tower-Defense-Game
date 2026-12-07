using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapPanel : BaseUIPanel
{
    [Serializable]
    public class MapOption
    {
        public Button button;
        public string sceneName;
        [Tooltip("Để trống sẽ tự động tìm Star bên trong StarImg01, StarImg02, StarImg03")]
        public GameObject[] starObjects;

        [NonSerialized] public Image image;
        [NonSerialized] public Color defaultColor;
        [NonSerialized] public List<GameObject> resolvedStars;
    }

    private static readonly string[] DefaultStarContainerNames = { "StarImg01", "StarImg02", "StarImg03" };

    [SerializeField] private Button _closeBtn;

    [Header("Map Selection")]
    [SerializeField] private List<MapOption> _mapOptions = new List<MapOption>();
    [SerializeField] private Button _playBtn;
    [SerializeField] private Color _selectedColor = Color.green;

    private string _selectedSceneName;

    private void Awake()
    {
        for (int i = 0; i < _mapOptions.Count; i++)
        {
            MapOption option = _mapOptions[i];
            if (option?.button == null) continue;

            option.image = option.button.GetComponent<Image>();
            if (option.image != null)
                option.defaultColor = option.image.color;

            ResolveStarObjects(option);
        }
    }

    private void Start()
    {
        if (_closeBtn != null)
        {
            _closeBtn.onClick.AddListener(HidePanel);
        }

        for (int i = 0; i < _mapOptions.Count; i++)
        {
            int index = i;
            MapOption option = _mapOptions[index];
            if (option?.button != null)
            {
                option.button.onClick.AddListener(() => SelectMap(index));
            }
        }

        if (_playBtn != null)
        {
            _playBtn.onClick.AddListener(PlaySelectedMap);
        }
    }

    private void OnEnable()
    {
        ResetSelection();
        RefreshMapStars();
    }

    private void ResolveStarObjects(MapOption option)
    {
        if (option == null) return;

        option.resolvedStars = new List<GameObject>();

        if (option.starObjects != null && option.starObjects.Length > 0)
        {
            foreach (var starObj in option.starObjects)
            {
                if (starObj != null)
                    option.resolvedStars.Add(starObj);
            }
            return;
        }

        if (option.button == null) return;

        Transform btnTransform = option.button.transform;
        foreach (string containerName in DefaultStarContainerNames)
        {
            Transform starContainer = btnTransform.Find(containerName);
            if (starContainer == null) continue;

            Transform yellowStar = starContainer.Find("Star");
            option.resolvedStars.Add(yellowStar != null ? yellowStar.gameObject : starContainer.gameObject);
        }
    }

    private void RefreshMapStars()
    {
        for (int i = 0; i < _mapOptions.Count; i++)
        {
            MapOption option = _mapOptions[i];
            if (option == null) continue;

            if (option.resolvedStars == null)
                ResolveStarObjects(option);

            bool isCompleted = PlayerSaveManager.IsMapCompleted(option.sceneName);
            for (int j = 0; j < option.resolvedStars.Count; j++)
            {
                GameObject starObj = option.resolvedStars[j];
                if (starObj == null) continue;

                if (isCompleted && starObj.transform.parent != null && !starObj.transform.parent.gameObject.activeSelf)
                {
                    starObj.transform.parent.gameObject.SetActive(true);
                }

                starObj.SetActive(isCompleted);
            }
        }
    }

    private void ResetSelection()
    {
        _selectedSceneName = null;

        if (_playBtn != null)
            _playBtn.gameObject.SetActive(false);

        for (int i = 0; i < _mapOptions.Count; i++)
        {
            MapOption option = _mapOptions[i];
            if (option?.image != null)
                option.image.color = option.defaultColor;
        }
    }

    private void SelectMap(int selectedIndex)
    {
        if (selectedIndex < 0 || selectedIndex >= _mapOptions.Count)
            return;

        MapOption selectedOption = _mapOptions[selectedIndex];
        if (selectedOption == null || string.IsNullOrEmpty(selectedOption.sceneName))
            return;

        _selectedSceneName = selectedOption.sceneName;

        for (int i = 0; i < _mapOptions.Count; i++)
        {
            MapOption option = _mapOptions[i];
            if (option?.image != null)
            {
                option.image.color = (i == selectedIndex) ? _selectedColor : option.defaultColor;
            }
        }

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
