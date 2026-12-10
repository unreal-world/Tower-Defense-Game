using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("UI/Effects/UI Image Outline (8-Dir)")]
[RequireComponent(typeof(Graphic))]
public class UIImageOutline : BaseMeshEffect
{
    [SerializeField] private Color _outlineColor = new Color(1f, 0.85f, 0.15f, 1f);
    [SerializeField] private float _thickness = 5f;
    [SerializeField] private bool _useGraphicAlpha = true;

    private readonly List<UIVertex> _verts = new List<UIVertex>();
    private readonly List<UIVertex> _resultVerts = new List<UIVertex>();

    private static readonly Vector2[] Directions =
    {
        new Vector2( 1f,  0f),
        new Vector2( 0.7071f,  0.7071f),
        new Vector2( 0f,  1f),
        new Vector2(-0.7071f,  0.7071f),
        new Vector2(-1f,  0f),
        new Vector2(-0.7071f, -0.7071f),
        new Vector2( 0f, -1f),
        new Vector2( 0.7071f, -0.7071f)
    };

    public Color OutlineColor
    {
        get => _outlineColor;
        set
        {
            if (_outlineColor == value) return;
            _outlineColor = value;
            if (graphic != null) graphic.SetVerticesDirty();
        }
    }

    public float Thickness
    {
        get => _thickness;
        set
        {
            if (Mathf.Approximately(_thickness, value)) return;
            _thickness = Mathf.Max(0f, value);
            if (graphic != null) graphic.SetVerticesDirty();
        }
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || _thickness <= 0.01f || _outlineColor.a <= 0.001f)
            return;

        _verts.Clear();
        vh.GetUIVertexStream(_verts);

        int baseCount = _verts.Count;
        if (baseCount == 0) return;

        int neededCapacity = baseCount * (Directions.Length + 1);
        if (_verts.Capacity < neededCapacity)
            _verts.Capacity = neededCapacity;

        // Vẽ 8 bản sao viền ở phía sau rồi giữ nguyên mesh gốc lên trên cùng
        _resultVerts.Clear();
        if (_resultVerts.Capacity < neededCapacity)
            _resultVerts.Capacity = neededCapacity;
        Color32 outlineColor32 = _outlineColor;

        for (int d = 0; d < Directions.Length; d++)
        {
            Vector2 offset = Directions[d] * _thickness;
            for (int i = 0; i < baseCount; i++)
            {
                UIVertex v = _verts[i];
                Vector3 pos = v.position;
                pos.x += offset.x;
                pos.y += offset.y;
                v.position = pos;

                Color32 c = outlineColor32;
                if (_useGraphicAlpha)
                    c.a = (byte)((c.a * v.color.a) / 255);
                v.color = c;

                _resultVerts.Add(v);
            }
        }

        // Thêm mesh gốc lên trên cùng
        for (int i = 0; i < baseCount; i++)
        {
            _resultVerts.Add(_verts[i]);
        }

        vh.Clear();
        vh.AddUIVertexTriangleStream(_resultVerts);
    }
}
