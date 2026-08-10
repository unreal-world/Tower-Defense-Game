using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TowerDefense.Map.UI
{
    public class MapNodeUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private Image outlineImage;
        [SerializeField] private Image backgroundGraphic;
        [SerializeField] private TextMeshProUGUI typeText;
        [SerializeField] private GameObject visitedCheckmark;
        [SerializeField] private GameObject lockIcon;

        [Header("Color States")]
        [SerializeField] private Color availableColor = new Color(1f, 0.9f, 0.3f, 1f); // Sáng phớt vàng
        [SerializeField] private Color visitedColor = new Color(0.4f, 0.4f, 0.4f, 0.7f);  // Xám mờ
        [SerializeField] private Color disabledColor = new Color(0.2f, 0.2f, 0.2f, 0.4f); // Tối mờ
        [SerializeField] private Color lockedColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);   // Khóa mờ

        [Header("Visual Icons (Optional)")]
        [SerializeField] private Sprite iconStart;
        [SerializeField] private Sprite iconEnemy;
        [SerializeField] private Sprite iconElite;
        [SerializeField] private Sprite iconRest;
        [SerializeField] private Sprite iconShop;
        [SerializeField] private Sprite iconEvent;
        [SerializeField] private Sprite iconBoss;

        public MapNodeData NodeData { get; private set; }
        private Vector3 originalScale;
        private bool isHovered = false;

        private void Awake()
        {
            originalScale = transform.localScale;
        }

        public void SetupNode(MapNodeData data)
        {
            NodeData = data;
            
            RectTransform rect = GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchorMin = new Vector2(0.5f, 0f);
                rect.anchorMax = new Vector2(0.5f, 0f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = data.position;
            }

            if (typeText != null)
            {
                typeText.text = GetNodeShortName(data.nodeType);
            }

            if (iconImage != null)
            {
                Sprite iconSprite = GetSpriteForType(data.nodeType);
                if (iconSprite != null)
                {
                    iconImage.sprite = iconSprite;
                    iconImage.gameObject.SetActive(true);
                }
            }

            UpdateStateVisual();
        }

        public void UpdateStateVisual()
        {
            if (NodeData == null) return;

            if (visitedCheckmark != null) visitedCheckmark.SetActive(NodeData.state == NodeState.Visited);
            if (lockIcon != null) lockIcon.SetActive(NodeData.state == NodeState.Disabled || NodeData.state == NodeState.Locked);

            Color targetColor = lockedColor;

            switch (NodeData.state)
            {
                case NodeState.Available:
                    targetColor = availableColor;
                    break;
                case NodeState.Visited:
                    targetColor = visitedColor;
                    break;
                case NodeState.Disabled:
                    targetColor = disabledColor;
                    break;
                case NodeState.Locked:
                    targetColor = lockedColor;
                    break;
            }

            if (backgroundGraphic != null) backgroundGraphic.color = targetColor;

            if (outlineImage != null)
            {
                outlineImage.color = NodeData.state == NodeState.Available 
                    ? Color.white 
                    : new Color(0.5f, 0.5f, 0.5f, 0.3f);
            }
        }

        private void Update()
        {
            // Animation nhịp thở (Pulse) khi Node ở trạng thái Available
            if (NodeData != null && NodeData.state == NodeState.Available)
            {
                float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.08f;
                float hoverBonus = isHovered ? 1.15f : 1.0f;
                transform.localScale = originalScale * pulse * hoverBonus;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (NodeData == null) return;

            if (NodeData.state == NodeState.Available)
            {
                Debug.Log($"[MapNodeUI] Node clicked: {NodeData.id}");
                MapManager.Instance.SelectNode(NodeData.id);
            }
            else
            {
                Debug.Log($"[MapNodeUI] Cannot click node {NodeData.id} - Current state: {NodeData.state}");
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isHovered = true;
            if (NodeData != null && NodeData.state == NodeState.Available)
            {
                transform.localScale = originalScale * 1.15f;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            if (NodeData != null && NodeData.state != NodeState.Available)
            {
                transform.localScale = originalScale;
            }
        }

        private Sprite GetSpriteForType(NodeType type)
        {
            switch (type)
            {
                case NodeType.Start: return iconStart;
                case NodeType.Enemy: return iconEnemy;
                case NodeType.Elite: return iconElite;
                case NodeType.RestSite: return iconRest;
                case NodeType.Shop: return iconShop;
                case NodeType.MysteryEvent: return iconEvent;
                case NodeType.Boss: return iconBoss;
                default: return null;
            }
        }

        private string GetNodeShortName(NodeType type)
        {
            switch (type)
            {
                case NodeType.Start: return "START";
                case NodeType.Enemy: return "STAGE";
                case NodeType.Elite: return "ELITE";
                case NodeType.RestSite: return "REST";
                case NodeType.Shop: return "SHOP";
                case NodeType.MysteryEvent: return "EVENT";
                case NodeType.Boss: return "BOSS";
                default: return "?";
            }
        }
    }
}
