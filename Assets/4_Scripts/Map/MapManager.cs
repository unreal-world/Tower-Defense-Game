using System;
using System.Collections.Generic;
using UnityEngine;

namespace TowerDefense.Map
{
    public class MapManager : MonoBehaviour
    {
        public static MapManager Instance { get; private set; }

        [Header("Map Generation Settings")]
        [SerializeField] private int totalLayers = 15;
        [SerializeField] private float mapWidth = 800f;
        [SerializeField] private float layerHeight = 160f;
        [SerializeField] private bool autoGenerateIfNoSave = true;

        public MapGraphData CurrentMap { get; private set; }

        public event Action<MapGraphData> OnMapLoaded;
        public event Action<MapNodeData> OnNodeSelected;
        public event Action<MapNodeData> OnNodeCompleted;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            InitializeMap();
        }

        public void InitializeMap()
        {
            if (MapSaveManager.HasSavedMap())
            {
                CurrentMap = MapSaveManager.LoadMap();
                Debug.Log("[MapManager] Loaded existing map progress.");
            }

            if (CurrentMap == null || CurrentMap.nodes == null || CurrentMap.nodes.Count == 0)
            {
                if (autoGenerateIfNoSave)
                {
                    GenerateNewMap();
                }
            }

            OnMapLoaded?.Invoke(CurrentMap);
        }

        public void GenerateNewMap()
        {
            Debug.Log("[MapManager] Generating brand new map...");
            CurrentMap = MapGenerator.GenerateMap(totalLayers, mapWidth, layerHeight);
            MapSaveManager.SaveMap(CurrentMap);
            OnMapLoaded?.Invoke(CurrentMap);
        }

        public bool SelectNode(string nodeId)
        {
            if (CurrentMap == null) return false;

            MapNodeData targetNode = CurrentMap.GetNode(nodeId);
            if (targetNode == null)
            {
                Debug.LogWarning($"[MapManager] Node {nodeId} not found!");
                return false;
            }

            if (targetNode.state != NodeState.Available)
            {
                Debug.LogWarning($"[MapManager] Node {nodeId} is in state {targetNode.state}, cannot be selected.");
                return false;
            }

            // 1. Chuyển node chọn thành Visited
            targetNode.state = NodeState.Visited;
            CurrentMap.currentNodeId = targetNode.id;
            CurrentMap.currentLayer = targetNode.layer;

            // 2. KHÓA TOÀN BỘ CÁC NODE KHÁC CÙNG TẦNG (DISABLED RULE)
            foreach (var node in CurrentMap.nodes)
            {
                if (node.layer == targetNode.layer && node.id != targetNode.id)
                {
                    node.state = NodeState.Disabled;
                }
                else if (node.layer < targetNode.layer && node.state == NodeState.Available)
                {
                    node.state = NodeState.Disabled;
                }
            }

            // 3. MỞ KHÓA (AVAILABLE) CÁC NODE KẾT NỐI Ở TẦNG TIẾP THEO
            foreach (var node in CurrentMap.nodes)
            {
                if (node.layer == targetNode.layer + 1)
                {
                    if (targetNode.nextNodeIds.Contains(node.id))
                    {
                        node.state = NodeState.Available;
                    }
                    else
                    {
                        node.state = NodeState.Disabled; // Khóa các node tầng trên không thuộc nhánh chọn
                    }
                }
            }

            // 4. Kiểm tra nếu chọn Boss Node
            if (targetNode.nodeType == NodeType.Boss)
            {
                Debug.Log("[MapManager] Boss Node Selected! Final stage reached.");
            }

            // 5. Tự động lưu tiến trình
            MapSaveManager.SaveMap(CurrentMap);

            // 6. Phát sự kiện
            OnNodeSelected?.Invoke(targetNode);
            HandleNodeAction(targetNode);

            return true;
        }

        public void CompleteCurrentNode()
        {
            if (CurrentMap == null || string.IsNullOrEmpty(CurrentMap.currentNodeId)) return;

            MapNodeData currentNode = CurrentMap.GetNode(CurrentMap.currentNodeId);
            if (currentNode != null)
            {
                if (currentNode.nodeType == NodeType.Boss)
                {
                    CurrentMap.isCompleted = true;
                    Debug.Log("[MapManager] Congratulations! Map completed.");
                }

                MapSaveManager.SaveMap(CurrentMap);
                OnNodeCompleted?.Invoke(currentNode);
            }
        }

        public void ResetProgress()
        {
            MapSaveManager.ClearSavedMap();
            GenerateNewMap();
        }

        private void HandleNodeAction(MapNodeData node)
        {
            Debug.Log($"[MapManager] Triggering action for Node: {node.id} | Type: {node.nodeType}");
            
            switch (node.nodeType)
            {
                case NodeType.Start:
                case NodeType.Enemy:
                    Debug.Log("[MapManager] Loading Normal Tower Defense Stage...");
                    break;
                case NodeType.Elite:
                    Debug.Log("[MapManager] Loading Elite Tower Defense Stage...");
                    break;
                case NodeType.Boss:
                    Debug.Log("[MapManager] Loading Boss Tower Defense Stage...");
                    break;
                case NodeType.RestSite:
                    Debug.Log("[MapManager] Opening Rest Site...");
                    break;
                case NodeType.Shop:
                    Debug.Log("[MapManager] Opening Tower Upgrade Shop...");
                    break;
                case NodeType.MysteryEvent:
                    Debug.Log("[MapManager] Triggering Random Event...");
                    break;
            }
        }
    }
}
