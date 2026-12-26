// PORTED_CLASS: UnityEngine.UI.Extensions.ScrollRectEx
using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("UI/Extensions/ScrollRectEx")]
    public class ScrollRectEx : ScrollRect
    {
        private bool _routeToParent;

        // PORTED_RVA: 0x684b780
        private void DoForParents<T>(Action<T> action) where T : IEventSystemHandler
        {
            Transform parent = transform.parent;
            while (parent != null)
            {
                T[] components = parent.GetComponents<T>();
                foreach (T obj in components)
                {
                    action(obj);
                }
                parent = parent.parent;
            }
        }

        // PORTED_RVA: 0x9579de8
        // PORTED_RVA: 0x9579ee0
        // PORTED_RVA: 0x957a478
        public override void OnInitializePotentialDrag(PointerEventData eventData)
        {
            DoForParents<IInitializePotentialDragHandler>(delegate(IInitializePotentialDragHandler parent)
            {
                parent.OnInitializePotentialDrag(eventData);
            });
            base.OnInitializePotentialDrag(eventData);
        }

        // PORTED_RVA: 0x9579ee8
        // PORTED_RVA: 0x9579fec
        // PORTED_RVA: 0x957a520
        public override void OnDrag(PointerEventData eventData)
        {
            if (_routeToParent)
            {
                DoForParents<IDragHandler>(delegate(IDragHandler parent)
                {
                    parent.OnDrag(eventData);
                });
            }
            else
            {
                base.OnDrag(eventData);
            }
        }

        // PORTED_RVA: 0x9579ff4
        // PORTED_RVA: 0x957a1a4
        // PORTED_RVA: 0x957a5c8
        public override void OnBeginDrag(PointerEventData eventData)
        {
            if (!horizontal && Math.Abs(eventData.delta.x) > Math.Abs(eventData.delta.y))
            {
                _routeToParent = true;
            }
            else if (!vertical && Math.Abs(eventData.delta.x) < Math.Abs(eventData.delta.y))
            {
                _routeToParent = true;
            }
            else
            {
                _routeToParent = false;
            }
            if (_routeToParent)
            {
                DoForParents<IBeginDragHandler>(delegate(IBeginDragHandler parent)
                {
                    parent.OnBeginDrag(eventData);
                });
            }
            else
            {
                base.OnBeginDrag(eventData);
            }
        }

        // PORTED_RVA: 0x957a1ac
        // PORTED_RVA: 0x957a2b0
        // PORTED_RVA: 0x957a670
        public override void OnEndDrag(PointerEventData eventData)
        {
            if (_routeToParent)
            {
                DoForParents<IEndDragHandler>(delegate(IEndDragHandler parent)
                {
                    parent.OnEndDrag(eventData);
                });
            }
            else
            {
                base.OnEndDrag(eventData);
            }
            _routeToParent = false;
        }

        // PORTED_RVA: 0x957a2b8
        // PORTED_RVA: 0x957a468
        // PORTED_RVA: 0x957a718
        public override void OnScroll(PointerEventData eventData)
        {
            if (!horizontal && Math.Abs(eventData.scrollDelta.x) > Math.Abs(eventData.scrollDelta.y))
            {
                _routeToParent = true;
            }
            else if (!vertical && Math.Abs(eventData.scrollDelta.x) < Math.Abs(eventData.scrollDelta.y))
            {
                _routeToParent = true;
            }
            else
            {
                _routeToParent = false;
            }
            if (_routeToParent)
            {
                DoForParents<IScrollHandler>(delegate(IScrollHandler parent)
                {
                    parent.OnScroll(eventData);
                });
            }
            else
            {
                base.OnScroll(eventData);
            }
        }

        // PORTED_RVA: 0x957a470
        public ScrollRectEx()
        {
        }
    }
}
