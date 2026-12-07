using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryPanel : BaseUIPanel
{
    [Header("UI References")]
    [SerializeField] private Button _homeBtn;
    [SerializeField] private RectTransform _victoryTextRect;
    [SerializeField] private RectTransform _rewardPanelRect;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private string _homeSceneName = "Home";

    [Header("Animation Settings")]
    [SerializeField] private float _textDropDuration = 0.6f;
    [SerializeField] private float _textStartOffsetY = 500f;
    [SerializeField] private float _rewardShowDelay = 0.15f;
    [SerializeField] private float _rewardShowDuration = 0.45f;
    [SerializeField] private float _buttonShowDelay = 0.5f;

    private Vector2 _targetTextPos;
    private Vector3 _targetRewardScale = Vector3.one;
    private CanvasGroup _rewardCanvasGroup;
    private Sequence _entranceSequence;

    private void Awake()
    {
        EnsureReferences();

        if (_victoryTextRect != null)
        {
            _targetTextPos = _victoryTextRect.anchoredPosition;
        }

        if (_rewardPanelRect != null)
        {
            _targetRewardScale = _rewardPanelRect.localScale;
            _rewardCanvasGroup = _rewardPanelRect.GetComponent<CanvasGroup>();
            if (_rewardCanvasGroup == null)
                _rewardCanvasGroup = _rewardPanelRect.gameObject.AddComponent<CanvasGroup>();
        }

        if (_homeBtn != null)
        {
            _homeBtn.onClick.AddListener(GoToHome);
        }
    }

    private void EnsureReferences()
    {
        if (_rewardPanelRect == null)
        {
            Transform rewardTrans = transform.Find("RewardPanel");
            if (rewardTrans != null)
                _rewardPanelRect = rewardTrans as RectTransform;
        }

        if (_rewardText == null && _rewardPanelRect != null)
        {
            Transform rewardTxtTrans = _rewardPanelRect.Find("RewardTxt");
            if (rewardTxtTrans != null)
                _rewardText = rewardTxtTrans.GetComponent<TextMeshProUGUI>();
        }
    }

    public override void ShowPanel()
    {
        base.ShowPanel();
        EnsureReferences();
        UpdateRewardText();

        _entranceSequence?.Kill();

        if (_homeBtn != null)
        {
            _homeBtn.gameObject.SetActive(false);
        }

        if (_rewardPanelRect != null)
        {
            _rewardPanelRect.DOKill();
            if (_rewardCanvasGroup == null)
            {
                _rewardCanvasGroup = _rewardPanelRect.GetComponent<CanvasGroup>();
                if (_rewardCanvasGroup == null)
                    _rewardCanvasGroup = _rewardPanelRect.gameObject.AddComponent<CanvasGroup>();
            }
            _rewardCanvasGroup.DOKill();
            _rewardPanelRect.localScale = Vector3.zero;
            _rewardCanvasGroup.alpha = 0f;
            _rewardPanelRect.gameObject.SetActive(false);
        }

        _entranceSequence = DOTween.Sequence()
            .SetUpdate(true)
            .SetLink(gameObject);

        if (_victoryTextRect != null)
        {
            _victoryTextRect.DOKill();
            _victoryTextRect.anchoredPosition = _targetTextPos + new Vector2(0f, _textStartOffsetY);

            _entranceSequence.Append(
                _victoryTextRect
                    .DOAnchorPos(_targetTextPos, _textDropDuration)
                    .SetEase(Ease.OutBack)
            );
        }

        if (_rewardPanelRect != null)
        {
            _entranceSequence.AppendInterval(_rewardShowDelay);
            _entranceSequence.AppendCallback(() =>
            {
                if (_rewardPanelRect != null)
                    _rewardPanelRect.gameObject.SetActive(true);
            });
            _entranceSequence.Append(
                _rewardPanelRect
                    .DOScale(_targetRewardScale, _rewardShowDuration)
                    .SetEase(Ease.OutBack)
            );
            if (_rewardCanvasGroup != null)
            {
                _entranceSequence.Join(
                    _rewardCanvasGroup.DOFade(1f, _rewardShowDuration * 0.7f)
                );
            }
        }

        _entranceSequence.AppendInterval(_buttonShowDelay);
        _entranceSequence.OnComplete(() =>
        {
            if (_homeBtn != null)
                _homeBtn.gameObject.SetActive(true);
        });
    }

    private void UpdateRewardText()
    {
        if (_rewardText == null) return;

        int reward = LevelManager.Instance != null ? LevelManager.Instance.VictoryReward : 0;
        _rewardText.text = reward.ToString();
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
