using System;
using System.Collections.Generic;
using UnityEngine;

namespace TowerDefense.Map
{
    [Serializable]
    public class MapNodeData
    {
        public string id;
        public int layer;
        public Vector2 position; // Tọa độ tương đối trên UI Canvas (x, y)
        public NodeType nodeType;
        public NodeState state;
        public List<string> nextNodeIds = new List<string>();
        public List<string> previousNodeIds = new List<string>();

        public MapNodeData() { }

        public MapNodeData(string id, int layer, Vector2 position, NodeType nodeType)
        {
            this.id = id;
            this.layer = layer;
            this.position = position;
            this.nodeType = nodeType;
            this.state = NodeState.Locked;
            this.nextNodeIds = new List<string>();
            this.previousNodeIds = new List<string>();
        }
    }
}
