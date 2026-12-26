// PORTED_CLASS: UnityEngine.UI.Extensions.DiamondGraph
using System;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/Primitives/Diamond Graph")]
    public class DiamondGraph : UIPrimitiveBase
    {
        public float a = 1f;

        public float b = 1f;

        public float c = 1f;

        public float d = 1f;

        // PORTED_RVA: 0x956be30
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            float num = rectTransform.rect.width / 2f;
            a = Math.Min(1f, Math.Max(0f, a));
            b = Math.Min(1f, Math.Max(0f, b));
            c = Math.Min(1f, Math.Max(0f, c));
            d = Math.Min(1f, Math.Max(0f, d));
            Color32 color = this.color;
            vh.AddVert(new Vector3((0f - a) * num, 0f), color, new Vector2(0f, 0f));
            vh.AddVert(new Vector3(0f, b * num), color, new Vector2(0f, 1f));
            vh.AddVert(new Vector3(c * num, 0f), color, new Vector2(1f, 1f));
            vh.AddVert(new Vector3(0f, (0f - d) * num), color, new Vector2(1f, 0f));
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(2, 3, 0);
        }

        // PORTED_RVA: 0x956c090
        public DiamondGraph()
        {
        }
    }
}
