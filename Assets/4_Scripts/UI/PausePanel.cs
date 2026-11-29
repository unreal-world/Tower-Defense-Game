using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PausePanel : BaseUIPanel
{
    [Header("Pause Controls")]
    [SerializeField] private Button _continueBtn;
    [SerializeField] private Button _replayBtn;
    [SerializeField] private Button _homeBtn;
    [SerializeField] private string _homeSceneName = "Home";

    private void Awake()
    {
        if (_continueBtn != null)
            _continueBtn.onClick.AddListener(ContinueGame);

        if (_replayBtn != null)
            _replayBtn.onClick.AddListener(ReplayGame);

        if (_homeBtn != null)
            _homeBtn.onClick.AddListener(GoToHome);
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        Time.timeScale = 0f;
    }

    public void ContinueGame()
    {
        Time.timeScale = 1f;
        HidePanel();
    }

    public void ReplayGame()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.ReloadCurrentScene();
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void GoToHome()
    {
        if (SceneTransitionManager.Instance != null)
        {
            SceneTransitionManager.Instance.LoadScene(_homeSceneName);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(_homeSceneName);
        }
    }
}
