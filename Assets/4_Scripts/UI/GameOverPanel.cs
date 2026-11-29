using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverPanel : BaseUIPanel
{
    [Header("UI References")]
    [SerializeField] private Button _replayBtn;
    [SerializeField] private RectTransform _gameOverTextRect;

    [Header("Animation Settings")]
    [SerializeField] private float _textDropDuration = 0.6f;
    [SerializeField] private float _textStartOffsetY = 500f;
    [SerializeField] private float _buttonShowDelay = 1f;

    private Vector2 _targetTextPos;
    private Sequence _entranceSequence;

    private void Awake()
    {
        if (_gameOverTextRect != null)
        {
            _targetTextPos = _gameOverTextRect.anchoredPosition;
        }

        if (_replayBtn != null)
        {
            _replayBtn.onClick.AddListener(Replay);
        }
    }

    public override void ShowPanel()
    {
        base.ShowPanel();

        _entranceSequence?.Kill();

        if (_replayBtn != null)
        {
            _replayBtn.gameObject.SetActive(false);
        }

        if (_gameOverTextRect != null)
        {
            _gameOverTextRect.DOKill();
            _gameOverTextRect.anchoredPosition = _targetTextPos + new Vector2(0f, _textStartOffsetY);

            _entranceSequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(gameObject);

            _entranceSequence.Append(
                _gameOverTextRect
                    .DOAnchorPos(_targetTextPos, _textDropDuration)
                    .SetEase(Ease.OutBack)
            );
            _entranceSequence.AppendInterval(_buttonShowDelay);
            _entranceSequence.OnComplete(() =>
            {
                if (_replayBtn != null)
                    _replayBtn.gameObject.SetActive(true);
            });
        }
        else if (_replayBtn != null)
        {
            _replayBtn.gameObject.SetActive(true);
        }
    }

    private void OnDestroy()
    {
        _entranceSequence?.Kill();
    }

    private void Replay()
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
}
