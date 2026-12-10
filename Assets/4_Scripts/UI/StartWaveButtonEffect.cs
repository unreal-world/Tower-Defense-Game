using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class StartWaveButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Scale Pulse Animation")]
    [SerializeField] private float _spawnPopDuration = 0.25f;
    [SerializeField] private float _minScaleMultiplier = 0.95f;
    [SerializeField] private float _maxScaleMultiplier = 1.12f;
    [SerializeField] private float _pulseHalfDuration = 0.55f;
    [SerializeField] private float _hoverScaleMultiplier = 1.18f;

    [Header("Outline Effect")]
    [SerializeField] private UIImageOutline _outline;
    [SerializeField] private Color _idleOutlineColor = new Color(1f, 0.85f, 0.15f, 0.95f);
    [SerializeField] private Color _hoverOutlineColor = new Color(1f, 0.96f, 0.55f, 1f);
    [SerializeField] private float _idleOutlineThickness = 5f;
    [SerializeField] private float _hoverOutlineThickness = 7.5f;

    private Vector3 _baseScale = Vector3.one;
    private Tween _scaleTween;
    private bool _isHovering;

    private void Awake()
    {
        _baseScale = transform.localScale;
        if (_outline == null)
            _outline = GetComponent<UIImageOutline>();
    }

    private void OnEnable()
    {
        _isHovering = false;
        ApplyOutline(false);
        PlaySpawnAndPulse();
    }

    private void OnDisable()
    {
        _scaleTween?.Kill();
        transform.DOKill();
        transform.localScale = _baseScale;
    }

    private void OnDestroy()
    {
        _scaleTween?.Kill();
        transform.DOKill();
    }

    private void PlaySpawnAndPulse()
    {
        _scaleTween?.Kill();
        transform.DOKill();

        if (_spawnPopDuration > 0f)
        {
            transform.localScale = Vector3.zero;
            _scaleTween = transform
                .DOScale(_baseScale * _minScaleMultiplier, _spawnPopDuration)
                .SetEase(Ease.OutBack)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    if (!_isHovering)
                        StartPulseLoop();
                });
        }
        else
        {
            transform.localScale = _baseScale * _minScaleMultiplier;
            StartPulseLoop();
        }
    }

    private void StartPulseLoop()
    {
        _scaleTween?.Kill();
        transform.DOKill();

        transform.localScale = _baseScale * _minScaleMultiplier;
        _scaleTween = transform
            .DOScale(_baseScale * _maxScaleMultiplier, _pulseHalfDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetLink(gameObject);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovering = true;
        ApplyOutline(true);

        _scaleTween?.Kill();
        transform.DOKill();
        _scaleTween = transform
            .DOScale(_baseScale * _hoverScaleMultiplier, 0.15f)
            .SetEase(Ease.OutBack)
            .SetLink(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovering = false;
        ApplyOutline(false);

        _scaleTween?.Kill();
        transform.DOKill();
        _scaleTween = transform
            .DOScale(_baseScale * _minScaleMultiplier, 0.15f)
            .SetEase(Ease.InOutSine)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                if (!_isHovering)
                    StartPulseLoop();
            });
    }

    private void ApplyOutline(bool hovered)
    {
        if (_outline == null) return;

        _outline.OutlineColor = hovered ? _hoverOutlineColor : _idleOutlineColor;
        _outline.Thickness = hovered ? _hoverOutlineThickness : _idleOutlineThickness;
    }
}
