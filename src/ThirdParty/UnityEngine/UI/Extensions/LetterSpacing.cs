// PORTED_CLASS: UnityEngine.UI.Extensions.LetterSpacing
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Effects/Extensions/Letter Spacing")]
    public class LetterSpacing : BaseMeshEffect
    {
        [SerializeField]
        private float m_spacing;

        public float spacing
        {
            // PORTED_RVA: 0x955d718
            get => m_spacing;
            // PORTED_RVA: 0x955d720
            set
            {
                if (m_spacing != value)
                {
                    m_spacing = value;
                    if (graphic != null)
                    {
                        graphic.SetVerticesDirty();
                    }
                }
            }
        }

        // PORTED_RVA: 0x955d710
        protected LetterSpacing()
        {
        }

        // PORTED_RVA: 0x955d7e4
        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive())
            {
                return;
            }
            List<UIVertex> list = new List<UIVertex>();
            vh.GetUIVertexStream(list);
            Text component = GetComponent<Text>();
            if (component == null)
            {
                Debug.LogWarning("LetterSpacing: Missing Text component");
                return;
            }
            string[] array = component.text.Split('\n');
            float num = spacing * (float)component.fontSize / 100f;
            float num2 = 0f;
            int num3 = 0;
            if (component.alignment == TextAnchor.LowerLeft || component.alignment == TextAnchor.MiddleLeft || component.alignment == TextAnchor.UpperLeft)
            {
                num2 = 0f;
            }
            else if (component.alignment == TextAnchor.LowerCenter || component.alignment == TextAnchor.MiddleCenter || component.alignment == TextAnchor.UpperCenter)
            {
                num2 = 0.5f;
            }
            else if (component.alignment == TextAnchor.LowerRight || component.alignment == TextAnchor.MiddleRight || component.alignment == TextAnchor.UpperRight)
            {
                num2 = 1f;
            }
            foreach (string text in array)
            {
                float num4 = (float)(text.Length - 1) * num * num2;
                for (int j = 0; j < text.Length; j++)
                {
                    int index = num3 * 6;
                    int index2 = num3 * 6 + 1;
                    int index3 = num3 * 6 + 2;
                    int index4 = num3 * 6 + 3;
                    int index5 = num3 * 6 + 4;
                    int index6 = num3 * 6 + 5;
                    if (index6 > list.Count - 1)
                    {
                        return;
                    }
                    UIVertex value = list[index];
                    UIVertex value2 = list[index2];
                    UIVertex value3 = list[index3];
                    UIVertex value4 = list[index4];
                    UIVertex value5 = list[index5];
                    UIVertex value6 = list[index6];
                    Vector3 vector = Vector3.right * (num * (float)j - num4);
                    value.position += vector;
                    value2.position += vector;
                    value3.position += vector;
                    value4.position += vector;
                    value5.position += vector;
                    value6.position += vector;
                    list[index] = value;
                    list[index2] = value2;
                    list[index3] = value3;
                    list[index4] = value4;
                    list[index5] = value5;
                    list[index6] = value6;
                    num3++;
                }
                num3++;
            }
            vh.Clear();
            vh.AddUIVertexTriangleStream(list);
        }
    }
}
