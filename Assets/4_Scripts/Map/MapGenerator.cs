using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TowerDefense.Map
{
    public static class MapGenerator
    {
        public static MapGraphData GenerateMap(int totalLayers = 15, float mapWidth = 800f, float layerHeight = 150f)
        {
            MapGraphData graph = new MapGraphData
            {
                totalLayers = totalLayers,
                currentLayer = -1,
                currentNodeId = "",
                isCompleted = false
            };

            List<List<MapNodeData>> layers = new List<List<MapNodeData>>();

            // 1. Sinh các Node cho từng Layer (từ Layer 0 đến Layer Boss N-1)
            for (int layerIndex = 0; layerIndex < totalLayers; layerIndex++)
            {
                List<MapNodeData> currentLayerNodes = new List<MapNodeData>();

                int countInLayer;
                if (layerIndex == 0)
                {
                    countInLayer = Random.Range(2, 4); // 2 - 3 Start Nodes ở đáy
                }
                else if (layerIndex == totalLayers - 1)
                {
                    countInLayer = 1; // 1 Boss Node ở đỉnh
                }
                else
                {
                    countInLayer = Random.Range(3, 6); // 3 - 5 Nodes ở tầng trung gian
                }

                // Phân bổ vị trí X đều kèm chút ngẫu nhiên nhẹ (jitter)
                float stepX = mapWidth / (countInLayer + 1);

                for (int i = 0; i < countInLayer; i++)
                {
                    string nodeId = $"Node_{layerIndex}_{i}";
                    float basePointerX = -mapWidth / 2f + stepX * (i + 1);
                    float jitterX = (layerIndex == 0 || layerIndex == totalLayers - 1) 
                        ? 0 
                        : Random.Range(-stepX * 0.2f, stepX * 0.2f);
                    
                    float posX = basePointerX + jitterX;
                    float posY = layerIndex * layerHeight;

                    NodeType type = GetNodeTypeForLayer(layerIndex, totalLayers);
                    MapNodeData node = new MapNodeData(nodeId, layerIndex, new Vector2(posX, posY), type);

                    // Trạng thái ban đầu: Layer 0 -> Available, các Layer khác -> Locked
                    if (layerIndex == 0)
                    {
                        node.state = NodeState.Available;
                    }
                    else
                    {
                        node.state = NodeState.Locked;
                    }

                    currentLayerNodes.Add(node);
                    graph.nodes.Add(node);
                }

                // Sắp xếp các node theo vị trí X tăng dần
                currentLayerNodes = currentLayerNodes.OrderBy(n => n.position.x).ToList();
                layers.Add(currentLayerNodes);
            }

            // 2. Nối dây giữa các tầng (Edge Connections)
            for (int l = 0; l < totalLayers - 1; l++)
            {
                List<MapNodeData> fromNodes = layers[l];
                List<MapNodeData> toNodes = layers[l + 1];

                // Đảm bảo từng node ở tầng L nối tới ít nhất 1 node ở tầng L+1
                for (int i = 0; i < fromNodes.Count; i++)
                {
                    MapNodeData from = fromNodes[i];
                    
                    float ratio = (float)i / Mathf.Max(1, fromNodes.Count - 1);
                    int targetIndex = Mathf.Clamp(Mathf.RoundToInt(ratio * (toNodes.Count - 1)), 0, toNodes.Count - 1);

                    ConnectNodes(from, toNodes[targetIndex]);

                    // Ngẫu nhiên nối thêm 1 nhánh bên cạnh
                    if (toNodes.Count > 1 && Random.value < 0.4f)
                    {
                        int extraOffset = Random.value < 0.5f ? -1 : 1;
                        int extraIndex = Mathf.Clamp(targetIndex + extraOffset, 0, toNodes.Count - 1);
                        if (extraIndex != targetIndex)
                        {
                            ConnectNodes(from, toNodes[extraIndex]);
                        }
                    }
                }

                // Đảm bảo MỌI node ở tầng L+1 đều có ít nhất 1 đường nối từ tầng L tới
                for (int j = 0; j < toNodes.Count; j++)
                {
                    MapNodeData to = toNodes[j];
                    if (to.previousNodeIds.Count == 0)
                    {
                        MapNodeData closestFrom = fromNodes.OrderBy(f => Mathf.Abs(f.position.x - to.position.x)).First();
                        ConnectNodes(closestFrom, to);
                    }
                }
            }

            return graph;
        }

        private static void ConnectNodes(MapNodeData from, MapNodeData to)
        {
            if (!from.nextNodeIds.Contains(to.id))
            {
                from.nextNodeIds.Add(to.id);
            }
            if (!to.previousNodeIds.Contains(from.id))
            {
                to.previousNodeIds.Add(from.id);
            }
        }

        private static NodeType GetNodeTypeForLayer(int layerIndex, int totalLayers)
        {
            if (layerIndex == 0) return NodeType.Start;
            if (layerIndex == totalLayers - 1) return NodeType.Boss;
            if (layerIndex == totalLayers - 2) return NodeType.RestSite; // Trạm nghỉ trước Boss
            if (layerIndex == 1) return Random.value < 0.8f ? NodeType.Enemy : NodeType.MysteryEvent;

            float rand = Random.value;
            if (rand < 0.45f) return NodeType.Enemy;
            if (rand < 0.65f) return NodeType.MysteryEvent;
            if (rand < 0.80f) return NodeType.Elite;
            if (rand < 0.90f) return NodeType.Shop;
            return NodeType.RestSite;
        }
    }
}
