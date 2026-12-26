// PORTED_CLASS: UnityEngine.UI.Extensions.CurvedLayout

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("Layout/Extensions/Curved Layout")]
    public class CurvedLayout : LayoutGroup
    {
        public Vector3 CurveOffset;

        [Tooltip("axis along which to place the items, Normalized before use")]
        public Vector3 itemAxis;

        [Tooltip("size of each item along the Normalized axis")]
        public float itemSize;

        public float centerpoint = 0.5f;

        // PORTED_RVA: 0x9564d00
        protected override void OnEnable()
        {
            base.OnEnable();
            CalculateRadial();
        }

        // PORTED_RVA: 0x9565080
        public override void SetLayoutHorizontal()
        {
        }

        // PORTED_RVA: 0x9565084
        public override void SetLayoutVertical()
        {
        }

        // PORTED_RVA: 0x9565088
        public override void CalculateLayoutInputVertical()
        {
            CalculateRadial();
        }

        // PORTED_RVA: 0x956508c
        public override void CalculateLayoutInputHorizontal()
        {
            CalculateRadial();
        }

        // PORTED_RVA: 0x9564d1c
        private void CalculateRadial()
        {
            m_Tracker.Clear();
            if (transform.childCount == 0)
            {
                return;
            }
            Vector2 pivot = new Vector2((float)((int)childAlignment % 3) * 0.5f, (float)((int)childAlignment / 3) * 0.5f);
            Vector3 vector = new Vector3(GetStartOffset(0, GetTotalPreferredSize(0)), GetStartOffset(1, GetTotalPreferredSize(1)), 0f);
            float num = 0f;
            float num2 = 1f / (float)transform.childCount;
            Vector3 vector2 = itemAxis.normalized * itemSize;
            for (int i = 0; i < transform.childCount; i++)
            {
                RectTransform rectTransform = (RectTransform)transform.GetChild(i);
                if (rectTransform != null)
                {
                    m_Tracker.Add(this, rectTransform, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.Pivot);
                    Vector3 vector3 = vector + vector2;
                    rectTransform.localPosition = (vector = vector3 + (num - centerpoint) * CurveOffset);
                    rectTransform.pivot = pivot;
                    rectTransform.anchorMin = (rectTransform.anchorMax = new Vector2(0.5f, 0.5f));
                    num += num2;
                }
            }
        }

        // PORTED_RVA: 0x9565090
        public CurvedLayout()
        {
        }
    }
}
