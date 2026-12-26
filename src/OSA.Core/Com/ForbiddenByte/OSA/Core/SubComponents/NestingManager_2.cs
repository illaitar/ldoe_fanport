// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.SubComponents.NestingManager`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.EventSystems;

namespace Com.ForbiddenByte.OSA.Core.SubComponents
{
    internal class NestingManager<TParams, TItemViewsHolder>
        : IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
        where TParams : BaseParams
        where TItemViewsHolder : BaseItemViewsHolder
    {
        private OSA<TParams, TItemViewsHolder> _Adapter;
        private InternalState<TItemViewsHolder> _InternalState;
        private IInitializePotentialDragHandler parentInitializePotentialDragHandler;
        private IBeginDragHandler parentBeginDragHandler;
        private IDragHandler parentDragHandler;
        private IEndDragHandler parentEndDragHandler;
        private IScrollHandler parentScrollHandler;
        private bool _SearchedAtLeastOnce;
        private bool _CurrentDragCapturedByParent;
        private bool _CurrentScrollConsumedByParent;

        public bool SearchedParentAtLeastOnce
        {
            // PORTED_RVA: 0x75bcba0
            get => _SearchedAtLeastOnce;
        }

        public bool CurrentDragCapturedByParent
        {
            // PORTED_RVA: 0x75bcba8
            get => _CurrentDragCapturedByParent;
        }

        public bool CurrentScrollConsumedByParent
        {
            // PORTED_RVA: 0x75bcbb0
            get => _CurrentScrollConsumedByParent;
        }

        // PORTED_RVA: 0x75bcbb8
        public NestingManager(OSA<TParams, TItemViewsHolder> adapter)
        {
            _Adapter = adapter;
            _InternalState = _Adapter._InternalState;
        }

        // PORTED_RVA: 0x75bcc08
        public void FindAndStoreNestedParent()
        {
            parentInitializePotentialDragHandler = null;
            parentBeginDragHandler = null;
            parentDragHandler = null;
            parentEndDragHandler = null;
            parentScrollHandler = null;

            Transform cur = _Adapter.transform;
            while ((cur = cur.parent) && parentInitializePotentialDragHandler == null)
            {
                parentInitializePotentialDragHandler = cur.GetComponent(typeof(IInitializePotentialDragHandler)) as IInitializePotentialDragHandler;
                if (parentInitializePotentialDragHandler != null)
                {
                    parentBeginDragHandler = parentInitializePotentialDragHandler as IBeginDragHandler;
                    if (parentBeginDragHandler == null)
                    {
                        parentInitializePotentialDragHandler = null;
                        continue;
                    }
                    parentDragHandler = parentInitializePotentialDragHandler as IDragHandler;
                    if (parentDragHandler == null)
                    {
                        parentInitializePotentialDragHandler = null;
                        parentBeginDragHandler = null;
                        continue;
                    }
                    parentEndDragHandler = parentInitializePotentialDragHandler as IEndDragHandler;
                    if (parentEndDragHandler == null)
                    {
                        parentInitializePotentialDragHandler = null;
                        parentBeginDragHandler = null;
                        parentDragHandler = null;
                        continue;
                    }
                }
            }

            if (parentInitializePotentialDragHandler != null)
            {
                parentScrollHandler = parentInitializePotentialDragHandler as IScrollHandler;
            }
            else
            {
                cur = _Adapter.transform;
                while ((cur = cur.parent) && parentScrollHandler == null)
                {
                    parentScrollHandler = cur.GetComponent(typeof(IScrollHandler)) as IScrollHandler;
                }
            }

            _SearchedAtLeastOnce = true;
        }

        // PORTED_RVA: 0x75bd00c
        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            _CurrentDragCapturedByParent = false;
            if (!_SearchedAtLeastOnce)
                FindAndStoreNestedParent();

            if (parentInitializePotentialDragHandler == null)
                return;

            parentInitializePotentialDragHandler.OnInitializePotentialDrag(eventData);
        }

        // PORTED_RVA: 0x75bd0d0
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (parentInitializePotentialDragHandler == null)
                return;

            if (!_Adapter.Parameters.DragEnabled)
            {
                _CurrentDragCapturedByParent = true;
            }
            else
            {
                Vector2 delta = eventData.delta;
                _CurrentDragCapturedByParent = (Mathf.Abs(delta.y) - Mathf.Abs(delta.x)) * _InternalState.hor1_vertMinus1 >= 0f;
                if (!_CurrentDragCapturedByParent)
                {
                    _CurrentDragCapturedByParent = CheckForForwardingToParent(delta);
                    if (!_CurrentDragCapturedByParent)
                        return;
                }
            }

            parentBeginDragHandler.OnBeginDrag(eventData);
        }

        // PORTED_RVA: 0x75bd244
        public void OnDrag(PointerEventData eventData)
        {
            if (parentInitializePotentialDragHandler == null)
                return;

            parentDragHandler.OnDrag(eventData);
        }

        // PORTED_RVA: 0x75bd300
        public void OnEndDrag(PointerEventData eventData)
        {
            if (parentInitializePotentialDragHandler == null)
                return;

            parentEndDragHandler.OnEndDrag(eventData);
            _CurrentDragCapturedByParent = false;
        }

        // PORTED_RVA: 0x75bd3b8
        public void OnScroll(PointerEventData eventData)
        {
            _CurrentScrollConsumedByParent = false;
            if (!_SearchedAtLeastOnce)
                FindAndStoreNestedParent();

            if (parentScrollHandler == null)
                return;

            if (_Adapter.Parameters.ScrollEnabled)
            {
                Vector2 scrollDelta = eventData.scrollDelta;
                scrollDelta.y = -scrollDelta.y;
                Vector2 scrollDeltaAfterSens = scrollDelta;
                _Adapter.Parameters.ApplyScrollSensitivityTo(ref scrollDeltaAfterSens);

                if (scrollDeltaAfterSens[_InternalState.hor0_vert1] != 0f)
                {
                    if (!CheckForForwardingToParent(scrollDeltaAfterSens))
                        return;
                }
                else
                {
                    if (scrollDelta[_InternalState.hor0_vert1] == 0f)
                    {
                        if (scrollDeltaAfterSens[1 - _InternalState.hor0_vert1] != 0f)
                            return;
                    }
                }
            }

            _CurrentScrollConsumedByParent = true;
            parentScrollHandler.OnScroll(eventData);
        }

        // PORTED_RVA: 0x75bd5f4
        private bool CheckForForwardingToParent(Vector2 delta)
        {
            if (!_Adapter.Parameters.ForwardDragSameDirectionAtBoundary)
                return false;

            float deltaAlongAxis = delta[_InternalState.hor0_vert1];
            double inset = deltaAlongAxis * _InternalState.hor1_vertMinus1 >= 0f
                ? _Adapter.ContentVirtualInsetFromViewportStart
                : _Adapter.ContentVirtualInsetFromViewportEnd;

            return inset >= -3d;
        }
    }
}
