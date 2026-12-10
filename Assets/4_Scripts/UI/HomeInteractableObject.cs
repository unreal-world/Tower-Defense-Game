using UnityEngine;
using UnityEngine.EventSystems;

public enum HomePanelTarget
{
    Shop = 0,
    HeroEquipment = 1,
    Map = 2,
    Settings = 3
}

[RequireComponent(typeof(SpriteRenderer))]
public class HomeInteractableObject : MonoBehaviour
{
    [Header("Target Panel")]
    [SerializeField] private HomePanelTarget _targetPanel;
    [SerializeField] private HomeMenuUI _homeMenuUI;

    [Header("Outline Effect")]
    [SerializeField] private Material _outlineMaterial;
    [SerializeField] private bool _alwaysShowOutline = true;
    [SerializeField] private Color _idleOutlineColor = new Color(1f, 0.85f, 0.25f, 0.75f);
    [SerializeField] private Color _hoverOutlineColor = new Color(1f, 0.96f, 0.55f, 1f);
    [SerializeField] private float _idleOutlineWidth = 16f;
    [SerializeField] private float _hoverOutlineWidth = 26f;
    [SerializeField] private float _pulseSpeed = 2.5f;
    [SerializeField] private float _alphaThreshold = 0.5f;

    [Header("Hover Scale Feedback")]
    [SerializeField] private float _hoverScaleMultiplier = 1.05f;
    [SerializeField] private float _scaleLerpSpeed = 10f;

    private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
    private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
    private static readonly int OutlineEnabledId = Shader.PropertyToID("_OutlineEnabled");
    private static readonly int AlphaThresholdId = Shader.PropertyToID("_AlphaThreshold");

    private SpriteRenderer _spriteRenderer;
    private MaterialPropertyBlock _propBlock;
    private Vector3 _originalScale;
    private bool _isHovering;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_outlineMaterial == null)
        {
            _outlineMaterial = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>("Assets/8_Shaders/HomeInteractableOutline.mat");
        }
    }
#endif

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _propBlock = new MaterialPropertyBlock();
        _originalScale = transform.localScale;

        if (_homeMenuUI == null)
        {
            _homeMenuUI = FindObjectOfType<HomeMenuUI>(true);
        }

        ApplyOutlineMaterial();
    }

    private void Start()
    {
        if (GetComponent<Collider2D>() == null)
        {
            gameObject.AddComponent<BoxCollider2D>();
        }

        UpdateOutlineVisual(false);
    }

    private void Update()
    {
        bool blocked = IsInteractionBlocked();
        if (blocked && _isHovering)
        {
            _isHovering = false;
        }

        UpdateOutlineVisual(_isHovering);

        Vector3 targetScale = _isHovering ? _originalScale * _hoverScaleMultiplier : _originalScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * _scaleLerpSpeed);
    }

    private void OnMouseEnter()
    {
        if (IsInteractionBlocked()) return;
        _isHovering = true;
    }

    private void OnMouseOver()
    {
        if (IsInteractionBlocked())
        {
            _isHovering = false;
            return;
        }

        _isHovering = true;
    }

    private void OnMouseExit()
    {
        _isHovering = false;
    }

    private void OnMouseUpAsButton()
    {
        if (IsInteractionBlocked()) return;

        _isHovering = false;
        OpenTargetPanel();
    }

    private void OpenTargetPanel()
    {
        if (_homeMenuUI == null)
            _homeMenuUI = FindObjectOfType<HomeMenuUI>(true);

        if (_homeMenuUI == null)
        {
            Debug.LogWarning($"[HomeInteractableObject] Không tìm thấy HomeMenuUI trong scene để mở {_targetPanel}!");
            return;
        }

        switch (_targetPanel)
        {
            case HomePanelTarget.Shop:
                _homeMenuUI.OpenShop();
                break;
            case HomePanelTarget.HeroEquipment:
                _homeMenuUI.OpenEquipment();
                break;
            case HomePanelTarget.Map:
                _homeMenuUI.OpenMap();
                break;
            case HomePanelTarget.Settings:
                _homeMenuUI.OpenSetting();
                break;
        }
    }

    private bool IsInteractionBlocked()
    {
        if (_homeMenuUI != null && _homeMenuUI.IsAnyPanelOpen)
            return true;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return true;

        return false;
    }

    private void ApplyOutlineMaterial()
    {
        if (_spriteRenderer == null) return;

        if (_outlineMaterial == null)
        {
            Shader outlineShader = Shader.Find("Custom/SpriteOutline");
            if (outlineShader != null)
            {
                _outlineMaterial = new Material(outlineShader);
            }
        }

        if (_outlineMaterial != null)
        {
            _spriteRenderer.sharedMaterial = _outlineMaterial;
        }
    }

    private void UpdateOutlineVisual(bool hovered)
    {
        if (_spriteRenderer == null) return;

        if (_propBlock == null)
            _propBlock = new MaterialPropertyBlock();

        _spriteRenderer.GetPropertyBlock(_propBlock);

        bool showOutline = hovered || _alwaysShowOutline;
        _propBlock.SetFloat(OutlineEnabledId, showOutline ? 1f : 0f);
        _propBlock.SetFloat(AlphaThresholdId, _alphaThreshold);

        if (hovered)
        {
            _propBlock.SetColor(OutlineColorId, _hoverOutlineColor);
            _propBlock.SetFloat(OutlineWidthId, _hoverOutlineWidth);
        }
        else if (_alwaysShowOutline)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * _pulseSpeed);
            Color pulsedColor = _idleOutlineColor;
            pulsedColor.a = Mathf.Lerp(_idleOutlineColor.a * 0.55f, _idleOutlineColor.a, pulse);
            float pulsedWidth = Mathf.Lerp(_idleOutlineWidth * 0.85f, _idleOutlineWidth * 1.1f, pulse);

            _propBlock.SetColor(OutlineColorId, pulsedColor);
            _propBlock.SetFloat(OutlineWidthId, pulsedWidth);
        }

        _spriteRenderer.SetPropertyBlock(_propBlock);
    }
}
