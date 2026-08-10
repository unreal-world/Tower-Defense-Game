using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TowerDefense.Map
{
    [Serializable]
    public class MapGraphData
    {
        public List<MapNodeData> nodes = new List<MapNodeData>();
        public int currentLayer = -1;
        public string currentNodeId = "";
        public bool isCompleted = false;
        public int totalLayers = 15;

        public MapNodeData GetNode(string id)
        {
            return nodes.FirstOrDefault(n => n.id == id);
        }

        public List<MapNodeData> GetNodesInLayer(int layer)
        {
            return nodes.Where(n => n.layer == layer).ToList();
        }
    }
}
