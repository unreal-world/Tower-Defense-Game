using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryPanel : BaseUIPanel
{
    [SerializeField] private Button _homeBtn;
    [SerializeField] private string _homeSceneName = "Home";

    private void Awake()
    {
        if (_panelType == PanelType.None)
            _panelType = PanelType.Victory;

        if (_homeBtn == null)
        {
            Transform btnTrans = transform.Find("HomeBtn");
            if (btnTrans != null)
                _homeBtn = btnTrans.GetComponent<Button>();
            else
                _homeBtn = GetComponentInChildren<Button>(true);
        }
    }

    private void Start()
    {
        if (_homeBtn != null)
        {
            _homeBtn.onClick.AddListener(GoToHome);
        }
    }

    public void GoToHome()
    {
        Time.timeScale = 1f;

        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.LoadScene(_homeSceneName);
        else
            SceneManager.LoadScene(_homeSceneName);
    }
}
