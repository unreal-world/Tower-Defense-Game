using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverPanel : BaseUIPanel
{
    [SerializeField] private Button _replayBtn;

    private void Start()
    {
        if (_replayBtn != null)
        {
            _replayBtn.onClick.AddListener(Replay);
        }
    }

    private void Replay()
    {
        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.ReloadCurrentScene();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
