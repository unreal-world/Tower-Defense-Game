using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TowerDefense.Map.UI
{
    public class MapUIController : MonoBehaviour
    {
        [Header("Scroll & Canvas Setup")]
        [SerializeField] private ScrollRect mapScrollRect;
        [SerializeField] private RectTransform contentContainer;

        [Header("Prefabs & Materials")]
        [SerializeField] private GameObject nodePrefab;
        [SerializeField] private GameObject linePrefab;
        [SerializeField] private float lineThickness = 4f;

        [Header("Padding & Layout")]
        [SerializeField] private float bottomPadding = 120f;
        [SerializeField] private float topPadding = 200f;

        private Dictionary<string, MapNodeUI> nodeUIInstances = new Dictionary<string, MapNodeUI>();
        private List<MapLineRenderer> lineUIInstances = new List<MapLineRenderer>();

        private void OnEnable()
        {
            TrySubscribe();
        }

        private void Start()
        {
            TrySubscribe();
            ValidateReferences();

            if (MapManager.Instance != null && MapManager.Instance.CurrentMap != null)
            {
                RenderMap(MapManager.Instance.CurrentMap);
            }
        }

        private void TrySubscribe()
        {
            if (MapManager.Instance != null)
            {
                MapManager.Instance.OnMapLoaded -= RenderMap;
                MapManager.Instance.OnMapLoaded += RenderMap;

                MapManager.Instance.OnNodeSelected -= HandleNodeSelected;
                MapManager.Instance.OnNodeSelected += HandleNodeSelected;
            }
        }

        private void ValidateReferences()
        {
            if (mapScrollRect == null) Debug.LogWarning("[MapUIController] 'Map Scroll Rect' is NOT assigned in the Inspector!", this);
            if (contentContainer == null) Debug.LogError("[MapUIController] 'Content Container' (RectTransform) is NOT assigned in the Inspector!", this);
            if (nodePrefab == null) Debug.LogError("[MapUIController] 'Node Prefab' is NOT assigned in the Inspector!", this);
            if (linePrefab == null) Debug.LogError("[MapUIController] 'Line Prefab' is NOT assigned in the Inspector!", this);
        }

        private void OnDisable()
        {
            if (MapManager.Instance != null)
            {
                MapManager.Instance.OnMapLoaded -= RenderMap;
                MapManager.Instance.OnNodeSelected -= HandleNodeSelected;
            }
        }

        public void RenderMap(MapGraphData mapData)
        {
            if (mapData == null || contentContainer == null) return;

            ClearMapUI();

            // Đảm bảo Content Container luôn chuẩn Pivot & Anchor: Bottom-Center (0.5, 0)
            contentContainer.anchorMin = new Vector2(0.5f, 0f);
            contentContainer.anchorMax = new Vector2(0.5f, 0f);
            contentContainer.pivot = new Vector2(0.5f, 0f);

            // Tính tổng chiều cao Content (Vertical Scroll)
            float maxPosY = 0f;
            foreach (var node in mapData.nodes)
            {
                if (node.position.y > maxPosY) maxPosY = node.position.y;
            }
            float totalContentHeight = maxPosY + bottomPadding + topPadding;
            contentContainer.sizeDelta = new Vector2(contentContainer.sizeDelta.x, totalContentHeight);

            // 1. Sinh các Đường Nối (Lines)
            foreach (var fromNode in mapData.nodes)
            {
                Vector2 adjustedFromPos = GetAdjustedPosition(fromNode.position);

                foreach (string nextId in fromNode.nextNodeIds)
                {
                    MapNodeData toNode = mapData.GetNode(nextId);
                    if (toNode != null)
                    {
                        Vector2 adjustedToPos = GetAdjustedPosition(toNode.position);

                        GameObject lineObj = Instantiate(linePrefab, contentContainer);
                        lineObj.name = $"Line_{fromNode.id}_To_{toNode.id}";
                        
                        MapLineRenderer lineRenderer = lineObj.GetComponent<MapLineRenderer>();
                        if (lineRenderer == null) lineRenderer = lineObj.AddComponent<MapLineRenderer>();

                        lineRenderer.DrawLine(adjustedFromPos, adjustedToPos, lineThickness, fromNode.state, toNode.state);
                        lineUIInstances.Add(lineRenderer);
                    }
                }
            }

            // 2. Sinh các Node UI
            foreach (var node in mapData.nodes)
            {
                GameObject nodeObj = Instantiate(nodePrefab, contentContainer);
                nodeObj.name = $"UI_{node.id}";

                MapNodeUI nodeUI = nodeObj.GetComponent<MapNodeUI>();
                if (nodeUI == null) nodeUI = nodeObj.AddComponent<MapNodeUI>();

                MapNodeData displayData = new MapNodeData
                {
                    id = node.id,
                    layer = node.layer,
                    position = GetAdjustedPosition(node.position),
                    nodeType = node.nodeType,
                    state = node.state,
                    nextNodeIds = node.nextNodeIds,
                    previousNodeIds = node.previousNodeIds
                };

                nodeUI.SetupNode(displayData);
                nodeUIInstances[node.id] = nodeUI;
            }

            // 3. Tự động cuộn đến Layer hiện tại
            ScrollToCurrentLayer(mapData.currentLayer, mapData.totalLayers);
        }

        private Vector2 GetAdjustedPosition(Vector2 origPos)
        {
            return new Vector2(origPos.x, origPos.y + bottomPadding);
        }

        private void HandleNodeSelected(MapNodeData selectedNode)
        {
            if (MapManager.Instance.CurrentMap != null)
            {
                foreach (var kvp in nodeUIInstances)
                {
                    MapNodeData data = MapManager.Instance.CurrentMap.GetNode(kvp.Key);
                    if (data != null)
                    {
                        kvp.Value.SetupNode(new MapNodeData
                        {
                            id = data.id,
                            layer = data.layer,
                            position = GetAdjustedPosition(data.position),
                            nodeType = data.nodeType,
                            state = data.state,
                            nextNodeIds = data.nextNodeIds,
                            previousNodeIds = data.previousNodeIds
                        });
                    }
                }

                ScrollToCurrentLayer(selectedNode.layer, MapManager.Instance.CurrentMap.totalLayers, animate: true);
            }
        }

        public void ScrollToCurrentLayer(int currentLayer, int totalLayers, bool animate = false)
        {
            if (mapScrollRect == null || totalLayers <= 1) return;

            StopAllCoroutines();
            StartCoroutine(ScrollToLayerRoutine(currentLayer, totalLayers, animate));
        }

        private System.Collections.IEnumerator ScrollToLayerRoutine(int currentLayer, int totalLayers, bool animate)
        {
            // Bắt buộc Canvas tính toán xong Layout trước khi đặt vị trí Scroll
            Canvas.ForceUpdateCanvases();
            yield return null;
            Canvas.ForceUpdateCanvases();

            int layer = Mathf.Max(0, currentLayer);
            float targetNormalized = Mathf.Clamp01((float)layer / (totalLayers - 1));

            if (!animate)
            {
                mapScrollRect.verticalNormalizedPosition = targetNormalized;
            }
            else
            {
                float startNormalized = mapScrollRect.verticalNormalizedPosition;
                float elapsed = 0f;
                float duration = 0.4f;

                while (elapsed < duration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                    mapScrollRect.verticalNormalizedPosition = Mathf.Lerp(startNormalized, targetNormalized, t);
                    yield return null;
                }
                mapScrollRect.verticalNormalizedPosition = targetNormalized;
            }
        }

        private void ClearMapUI()
        {
            foreach (var kvp in nodeUIInstances)
            {
                if (kvp.Value != null) Destroy(kvp.Value.gameObject);
            }
            nodeUIInstances.Clear();

            foreach (var line in lineUIInstances)
            {
                if (line != null) Destroy(line.gameObject);
            }
            lineUIInstances.Clear();
        }
    }
}
