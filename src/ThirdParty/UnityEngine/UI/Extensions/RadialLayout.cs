// PORTED_CLASS: UnityEngine.UI.Extensions.RadialLayout
using System;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("Layout/Extensions/Radial Layout")]
    public class RadialLayout : LayoutGroup
    {
        public float fDistance;
        [Range(0f, 360f)]
        public float MinAngle;
        [Range(0f, 360f)]
        public float MaxAngle;
        [Range(0f, 360f)]
        public float StartAngle;

        // PORTED_RVA: 0x9567534
        protected override void OnEnable()
        {
            base.OnEnable();
            CalculateRadial();
        }

        // PORTED_RVA: 0x956775c
        public override void SetLayoutHorizontal()
        {
        }

        // PORTED_RVA: 0x9567760
        public override void SetLayoutVertical()
        {
        }

        // PORTED_RVA: 0x9567764
        public override void CalculateLayoutInputVertical()
        {
            CalculateRadial();
        }

        // PORTED_RVA: 0x9567768
        public override void CalculateLayoutInputHorizontal()
        {
            CalculateRadial();
        }

        // PORTED_RVA: 0x9567550
        private void CalculateRadial()
        {
            m_Tracker.Clear();
            if (transform.childCount == 0)
            {
                return;
            }
            float num = (MaxAngle - MinAngle) / (float)transform.childCount;
            float num2 = StartAngle;
            for (int i = 0; i < transform.childCount; i++)
            {
                RectTransform rectTransform = (RectTransform)transform.GetChild(i);
                if (rectTransform != null)
                {
                    m_Tracker.Add(this, rectTransform, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition | DrivenTransformProperties.Pivot);
                    Vector3 vector = new Vector3(Mathf.Cos(num2 * ((float)Math.PI / 180f)), Mathf.Sin(num2 * ((float)Math.PI / 180f)), 0f);
                    rectTransform.localPosition = vector * fDistance;
                    rectTransform.anchorMin = (rectTransform.anchorMax = (rectTransform.pivot = new Vector2(0.5f, 0.5f)));
                    num2 += num;
                }
            }
        }

        // PORTED_RVA: 0x956776c
        public RadialLayout()
        {
        }
    }
}
