// PORTED_CLASS: frame8.ThirdParty.UI.ScrollRectNested
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace frame8.ThirdParty.UI
{
    public class ScrollRectNested : global::UnityEngine.UI.ScrollRect
    {
        private global::UnityEngine.UI.ScrollRect _ParentScrollRect;
        private bool _RouteToParent;

        // PORTED_RVA: 0x9038618
        protected override void Start()
        {
            base.Start();
            var tr = transform;
            while (!_ParentScrollRect)
            {
                tr = tr.parent;
                if (!tr)
                    break;
                _ParentScrollRect = tr.GetComponent<global::UnityEngine.UI.ScrollRect>();
            }
        }

        // PORTED_RVA: 0x9038714
        public override void OnInitializePotentialDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_ParentScrollRect)
                ((global::UnityEngine.EventSystems.IInitializePotentialDragHandler)_ParentScrollRect).OnInitializePotentialDrag(eventData);
            base.OnInitializePotentialDrag(eventData);
        }

        // PORTED_RVA: 0x903880c
        public override void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if ((!horizontal && global::System.Math.Abs(eventData.delta.x) > global::System.Math.Abs(eventData.delta.y))
                || (!vertical && global::System.Math.Abs(eventData.delta.x) < global::System.Math.Abs(eventData.delta.y)))
            {
                _RouteToParent = true;
                if (_ParentScrollRect)
                    ((global::UnityEngine.EventSystems.IBeginDragHandler)_ParentScrollRect).OnBeginDrag(eventData);
                return;
            }

            _RouteToParent = false;
            base.OnBeginDrag(eventData);
        }

        // PORTED_RVA: 0x90389b0
        public override void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_RouteToParent)
            {
                if (_ParentScrollRect)
                    ((global::UnityEngine.EventSystems.IDragHandler)_ParentScrollRect).OnDrag(eventData);
                return;
            }

            base.OnDrag(eventData);
        }

        // PORTED_RVA: 0x9038abc
        public override void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_RouteToParent)
            {
                if (_ParentScrollRect)
                    ((global::UnityEngine.EventSystems.IEndDragHandler)_ParentScrollRect).OnEndDrag(eventData);
            }
            else
            {
                base.OnEndDrag(eventData);
            }

            _RouteToParent = false;
        }

        // PORTED_RVA: 0x9038bc0
        public ScrollRectNested()
        {
        }
    }
}
