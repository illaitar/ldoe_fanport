// PORTED_CLASS: UnityEngine.UI.Extensions.NicerOutline
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Effects/Extensions/Nicer Outline")]
    public class NicerOutline : BaseMeshEffect
    {
        [SerializeField]
        private Color m_EffectColor = new Color(0f, 0f, 0f, 0.5f);

        [SerializeField]
        private Vector2 m_EffectDistance = new Vector2(1f, -1f);

        [SerializeField]
        private bool m_UseGraphicAlpha = true;

        public Color effectColor
        {
            // PORTED_RVA: 0x955de48
            get => m_EffectColor;
            // PORTED_RVA: 0x955de54
            set
            {
                m_EffectColor = value;
                if (graphic != null)
                {
                    graphic.SetVerticesDirty();
                }
            }
        }

        public Vector2 effectDistance
        {
            // PORTED_RVA: 0x955df28
            get => m_EffectDistance;
            // PORTED_RVA: 0x955df30
            set
            {
                if (value.x > 600f)
                {
                    value.x = 600f;
                }
                if (value.x < -600f)
                {
                    value.x = -600f;
                }
                if (value.y > 600f)
                {
                    value.y = 600f;
                }
                if (value.y < -600f)
                {
                    value.y = -600f;
                }
                if (!(m_EffectDistance == value))
                {
                    m_EffectDistance = value;
                    if (graphic != null)
                    {
                        graphic.SetVerticesDirty();
                    }
                }
            }
        }

        public bool useGraphicAlpha
        {
            // PORTED_RVA: 0x955e030
            get => m_UseGraphicAlpha;
            // PORTED_RVA: 0x955e038
            set
            {
                m_UseGraphicAlpha = value;
                if (graphic != null)
                {
                    graphic.SetVerticesDirty();
                }
            }
        }

        // PORTED_RVA: 0x955e0f0
        protected void ApplyShadowZeroAlloc(List<UIVertex> verts, Color32 color, int start, int end, float x, float y)
        {
            int num = verts.Count * 2;
            if (verts.Capacity < num)
            {
                verts.Capacity = num;
            }
            for (int i = start; i < end; i++)
            {
                UIVertex uIVertex = verts[i];
                verts.Add(uIVertex);
                Vector3 position = uIVertex.position;
                position.x += x;
                position.y += y;
                uIVertex.position = position;
                Color32 color2 = color;
                if (m_UseGraphicAlpha)
                {
                    color2.a = (byte)(color2.a * verts[i].color.a / 255);
                }
                uIVertex.color = color2;
                verts[i] = uIVertex;
            }
        }

        // PORTED_RVA: 0x955e3e0
        protected void ApplyShadow(List<UIVertex> verts, Color32 color, int start, int end, float x, float y)
        {
            int num = verts.Count * 2;
            if (verts.Capacity < num)
            {
                verts.Capacity = num;
            }
            ApplyShadowZeroAlloc(verts, color, start, end, x, y);
        }

        // PORTED_RVA: 0x955e4bc
        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive())
            {
                return;
            }
            List<UIVertex> list = new List<UIVertex>();
            vh.GetUIVertexStream(list);
            Text component = GetComponent<Text>();
            float num = 1f;
            if ((bool)component && component.resizeTextForBestFit)
            {
                num = (float)component.cachedTextGenerator.fontSizeUsedForBestFit / (float)(component.resizeTextMaxSize - 1);
            }
            float num2 = effectDistance.x * num;
            float num3 = effectDistance.y * num;
            int start = 0;
            int count = list.Count;
            ApplyShadow(list, effectColor, start, list.Count, num2, num3);
            start = count;
            count = list.Count;
            ApplyShadow(list, effectColor, start, list.Count, num2, 0f - num3);
            start = count;
            count = list.Count;
            ApplyShadow(list, effectColor, start, list.Count, 0f - num2, num3);
            start = count;
            count = list.Count;
            ApplyShadow(list, effectColor, start, list.Count, 0f - num2, 0f - num3);
            start = count;
            count = list.Count;
            ApplyShadow(list, effectColor, start, list.Count, num2, 0f);
            start = count;
            count = list.Count;
            ApplyShadow(list, effectColor, start, list.Count, 0f - num2, 0f);
            start = count;
            count = list.Count;
            ApplyShadow(list, effectColor, start, list.Count, 0f, num3);
            start = count;
            ApplyShadow(list, effectColor, start, list.Count, 0f, 0f - num3);
            vh.Clear();
            vh.AddUIVertexTriangleStream(list);
        }

        // PORTED_RVA: 0x955e814
        public NicerOutline()
        {
        }
    }
}
