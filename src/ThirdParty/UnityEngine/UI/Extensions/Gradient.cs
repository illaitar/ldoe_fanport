// PORTED_CLASS: UnityEngine.UI.Extensions.Gradient
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Effects/Extensions/Gradient")]
    public class Gradient : BaseMeshEffect
    {
        public GradientMode gradientMode;

        public GradientDir gradientDir;

        public bool overwriteAllColor;

        public Color vertex1 = Color.white;

        public Color vertex2 = Color.black;

        private Graphic targetGraphic;

        // PORTED_RVA: 0x9557678
        protected override void Start()
        {
            targetGraphic = GetComponent<Graphic>();
        }

        // PORTED_RVA: 0x95576d0
        public override void ModifyMesh(VertexHelper vh)
        {
            if (targetGraphic == null)
            {
                targetGraphic = GetComponent<Graphic>();
            }
            int currentVertCount = vh.currentVertCount;
            if (!IsActive() || currentVertCount == 0)
            {
                return;
            }
            List<UIVertex> list = new List<UIVertex>();
            vh.GetUIVertexStream(list);
            UIVertex vertex = default(UIVertex);
            if (gradientMode == GradientMode.Global)
            {
                if (gradientDir == GradientDir.DiagonalLeftToRight || gradientDir == GradientDir.DiagonalRightToLeft)
                {
                    gradientDir = GradientDir.Vertical;
                }
                float num = (gradientDir == GradientDir.Vertical) ? list[list.Count - 1].position.y : list[list.Count - 1].position.x;
                float num2 = (gradientDir == GradientDir.Vertical) ? list[0].position.y : list[0].position.x;
                float num3 = num2 - num;
                for (int i = 0; i < currentVertCount; i++)
                {
                    vh.PopulateUIVertex(ref vertex, i);
                    if (overwriteAllColor || !((Color)vertex.color != targetGraphic.color))
                    {
                        vertex.color = (Color)vertex.color * Color.Lerp(vertex2, vertex1, (((gradientDir == GradientDir.Vertical) ? vertex.position.y : vertex.position.x) - num) / num3);
                        vh.SetUIVertex(vertex, i);
                    }
                }
                return;
            }
            for (int j = 0; j < currentVertCount; j++)
            {
                vh.PopulateUIVertex(ref vertex, j);
                if (overwriteAllColor || CompareCarefully(vertex.color, targetGraphic.color))
                {
                    switch (gradientDir)
                    {
                        case GradientDir.Vertical:
                            vertex.color = (Color)vertex.color * ((j % 4 == 0 || (j - 1) % 4 == 0) ? vertex1 : vertex2);
                            break;
                        case GradientDir.Horizontal:
                            vertex.color = (Color)vertex.color * ((j % 4 == 0 || (j + 1) % 4 == 0) ? vertex1 : vertex2);
                            break;
                        case GradientDir.DiagonalLeftToRight:
                            vertex.color = (Color)vertex.color * ((j % 4 == 0) ? vertex1 : ((j % 4 == 2) ? vertex2 : Color.Lerp(vertex2, vertex1, 0.5f)));
                            break;
                        case GradientDir.DiagonalRightToLeft:
                            vertex.color = (Color)vertex.color * (((j - 1) % 4 == 0) ? vertex1 : (((j + 1) % 4 == 0) ? vertex2 : Color.Lerp(vertex2, vertex1, 0.5f)));
                            break;
                    }
                    vh.SetUIVertex(vertex, j);
                }
            }
        }

        // PORTED_RVA: 0x9557d68
        private bool CompareCarefully(Color col1, Color col2)
        {
            if (Mathf.Abs(col1.r - col2.r) < 0.003f && Mathf.Abs(col1.g - col2.g) < 0.003f && Mathf.Abs(col1.b - col2.b) < 0.003f && Mathf.Abs(col1.a - col2.a) < 0.003f)
            {
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x9557db0
        public Gradient()
        {
        }
    }
}
