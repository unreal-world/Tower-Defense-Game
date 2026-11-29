using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryPanel : BaseUIPanel
{
    [Header("UI References")]
    [SerializeField] private Button _homeBtn;
    [SerializeField] private RectTransform _victoryTextRect;
    [SerializeField] private string _homeSceneName = "Home";

    [Header("Animation Settings")]
    [SerializeField] private float _textDropDuration = 0.6f;
    [SerializeField] private float _textStartOffsetY = 500f;
    [SerializeField] private float _buttonShowDelay = 1f;

    private Vector2 _targetTextPos;
    private Sequence _entranceSequence;

    private void Awake()
    {
        if (_victoryTextRect != null)
        {
            _targetTextPos = _victoryTextRect.anchoredPosition;
        }

        if (_homeBtn != null)
        {
            _homeBtn.onClick.AddListener(GoToHome);
        }
    }

    public override void ShowPanel()
    {
        base.ShowPanel();

        _entranceSequence?.Kill();

        if (_homeBtn != null)
        {
            _homeBtn.gameObject.SetActive(false);
        }

        if (_victoryTextRect != null)
        {
            _victoryTextRect.DOKill();
            _victoryTextRect.anchoredPosition = _targetTextPos + new Vector2(0f, _textStartOffsetY);

            _entranceSequence = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(gameObject);

            _entranceSequence.Append(
                _victoryTextRect
                    .DOAnchorPos(_targetTextPos, _textDropDuration)
                    .SetEase(Ease.OutBack)
            );
            _entranceSequence.AppendInterval(_buttonShowDelay);
            _entranceSequence.OnComplete(() =>
            {
                if (_homeBtn != null)
                    _homeBtn.gameObject.SetActive(true);
            });
        }
        else if (_homeBtn != null)
        {
            _homeBtn.gameObject.SetActive(true);
        }
    }

    private void OnDestroy()
    {
        _entranceSequence?.Kill();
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
