// PORTED_CLASS: Kefir.Runtime.UI.GraphicBake.GraphicBakeUtility
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Kefir.Runtime.UI.GraphicBake
{
    public static class GraphicBakeUtility
    {
        // PORTED_RVA: 0x88ac5c8
        private static readonly VertexHelper _vertexHelper = new VertexHelper();
        private static readonly List<UIVertex> _buffer = new List<UIVertex>();
        private static readonly List<UIVertex> _buffer2 = new List<UIVertex>();

        // PORTED_RVA: 0x88abf8c
        public static void Collect(Transform transform, List<Graphic> graphics, VertexHelper vertexHelper)
        {
            for (int i = 0; i < graphics.Count; i++)
            {
                if (graphics[i] is IGraphicBakeTarget target && target.Enable)
                {
                    target.GetVertices(_vertexHelper);
                    _vertexHelper.GetUIVertexStream(_buffer);
                    TransformVertices(target.RectTransform, transform, _buffer);
                    _buffer2.AddRange(_buffer);
                    _vertexHelper.Clear();
                    _buffer.Clear();
                }
            }

            vertexHelper.Clear();
            vertexHelper.AddUIVertexTriangleStream(_buffer2);
            _buffer2.Clear();
        }

        // PORTED_RVA: 0x88ac3cc
        public static void TransformVertices(Transform from, Transform to, List<UIVertex> vertices)
        {
            Matrix4x4 matrix = to.worldToLocalMatrix * from.localToWorldMatrix;
            for (int i = 0; i < vertices.Count; i++)
            {
                UIVertex vertex = vertices[i];
                vertex.position = matrix.MultiplyPoint3x4(vertex.position);
                vertices[i] = vertex;
            }
        }
    }
}
