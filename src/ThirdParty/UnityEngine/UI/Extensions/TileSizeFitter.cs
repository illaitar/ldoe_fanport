// PORTED_CLASS: UnityEngine.UI.Extensions.TileSizeFitter
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("Layout/Extensions/Tile Size Fitter")]
    public class TileSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController
    {
        [SerializeField]
        private Vector2 m_Border = Vector2.zero;
        [SerializeField]
        private Vector2 m_TileSize = Vector2.zero;
        private RectTransform m_Rect;
        private DrivenRectTransformTracker m_Tracker;

        public Vector2 Border
        {
            // PORTED_RVA: 0x9569400
            get
            {
                return m_Border;
            }
            // PORTED_RVA: 0x9569408
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_Border, value))
                {
                    SetDirty();
                }
            }
        }

        public Vector2 TileSize
        {
            // PORTED_RVA: 0x95694c4
            get
            {
                return m_TileSize;
            }
            // PORTED_RVA: 0x95694cc
            set
            {
                if (SetPropertyUtility.SetStruct(ref m_TileSize, value))
                {
                    SetDirty();
                }
            }
        }

        private RectTransform rectTransform
        {
            // PORTED_RVA: 0x956955c
            get
            {
                if (m_Rect == null)
                {
                    m_Rect = GetComponent<RectTransform>();
                }
                return m_Rect;
            }
        }

        // PORTED_RVA: 0x95695fc
        protected override void OnEnable()
        {
            base.OnEnable();
            SetDirty();
        }

        // PORTED_RVA: 0x9569634
        protected override void OnDisable()
        {
            m_Tracker.Clear();
            LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
            base.OnDisable();
        }

        // PORTED_RVA: 0x95696b4
        protected override void OnRectTransformDimensionsChange()
        {
            UpdateRect();
        }

        // PORTED_RVA: 0x95696b8
        private void UpdateRect()
        {
            if (IsActive())
            {
                m_Tracker.Clear();
                m_Tracker.Add(this, rectTransform, DrivenTransformProperties.Anchors | DrivenTransformProperties.AnchoredPosition);
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.anchoredPosition = Vector2.zero;
                m_Tracker.Add(this, rectTransform, DrivenTransformProperties.SizeDelta);
                Vector2 vector = GetParentSize() - Border;
                if (TileSize.x > 0.001f)
                {
                    vector.x -= Mathf.Floor(vector.x / TileSize.x) * TileSize.x;
                }
                else
                {
                    vector.x = 0f;
                }
                if (TileSize.y > 0.001f)
                {
                    vector.y -= Mathf.Floor(vector.y / TileSize.y) * TileSize.y;
                }
                else
                {
                    vector.y = 0f;
                }
                rectTransform.sizeDelta = -vector;
            }
        }

        // PORTED_RVA: 0x95698a4
        private Vector2 GetParentSize()
        {
            RectTransform rectTransform = this.rectTransform.parent as RectTransform;
            if (!rectTransform)
            {
                return Vector2.zero;
            }
            return rectTransform.rect.size;
        }

        // PORTED_RVA: 0x95699d0
        public virtual void SetLayoutHorizontal()
        {
        }

        // PORTED_RVA: 0x95699d4
        public virtual void SetLayoutVertical()
        {
        }

        // PORTED_RVA: 0x9569498
        protected void SetDirty()
        {
            if (IsActive())
            {
                UpdateRect();
            }
        }

        // PORTED_RVA: 0x95699d8
        public TileSizeFitter()
        {
        }
    }
}
