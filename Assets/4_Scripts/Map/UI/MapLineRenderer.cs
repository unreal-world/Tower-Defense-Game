using UnityEngine;
using UnityEngine.UI;

namespace TowerDefense.Map.UI
{
    public class MapLineRenderer : MonoBehaviour
    {
        [SerializeField] private Image lineImage;

        [Header("Line Colors")]
        [SerializeField] private Color activePathColor = new Color(1f, 0.85f, 0.3f, 0.9f); // Đường đã đi qua
        [SerializeField] private Color availablePathColor = new Color(0.9f, 0.9f, 0.9f, 0.6f); // Đường mở tiếp theo
        [SerializeField] private Color disabledPathColor = new Color(0.3f, 0.3f, 0.3f, 0.25f); // Đường bị khóa

        private RectTransform rectTransform;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            if (lineImage == null)
            {
                lineImage = GetComponent<Image>();
                if (lineImage == null)
                {
                    lineImage = gameObject.AddComponent<Image>();
                }
            }
        }

        public void DrawLine(Vector2 startPos, Vector2 endPos, float thickness, NodeState startState, NodeState endState)
        {
            if (rectTransform == null) rectTransform = GetComponent<RectTransform>();

            Vector2 direction = (endPos - startPos);
            float distance = direction.magnitude;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            rectTransform.anchorMin = new Vector2(0.5f, 0f);
            rectTransform.anchorMax = new Vector2(0.5f, 0f);
            rectTransform.pivot = new Vector2(0f, 0.5f);

            rectTransform.anchoredPosition = startPos;
            rectTransform.sizeDelta = new Vector2(distance, thickness);
            rectTransform.localRotation = Quaternion.Euler(0, 0, angle);

            Color targetColor = disabledPathColor;

            if (startState == NodeState.Visited && endState == NodeState.Visited)
            {
                targetColor = activePathColor;
            }
            else if (startState == NodeState.Visited && endState == NodeState.Available)
            {
                targetColor = availablePathColor;
            }
            else if (startState == NodeState.Available || endState == NodeState.Available)
            {
                targetColor = availablePathColor;
            }
            else
            {
                targetColor = disabledPathColor;
            }

            if (lineImage != null)
            {
                lineImage.color = targetColor;
            }
        }
    }
}
