// PORTED_CLASS: Kefir.Runtime.UI.SpriteGroup.SpriteGroupUtility
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Kefir.Runtime.UI.SpriteGroup
{
    public static class SpriteGroupUtility
    {
        // PORTED_RVA: 0x88abe6c
        private static readonly List<UIVertex> _buffer = new List<UIVertex>();

        // PORTED_RVA: 0x88abc28
        public static void SetGroup(VertexHelper vertexHelper, int group)
        {
            vertexHelper.GetUIVertexStream(_buffer);
            vertexHelper.Clear();
            SetGroup(_buffer, group);
            vertexHelper.AddUIVertexTriangleStream(_buffer);
            _buffer.Clear();
        }

        // PORTED_RVA: 0x88abd5c
        public static void SetGroup(List<UIVertex> vertices, int group)
        {
            for (int i = 0; i < vertices.Count; i++)
            {
                UIVertex vertex = vertices[i];
                vertex.uv3 = new Vector2(group, 0f);
                vertices[i] = vertex;
            }
        }
    }
}
