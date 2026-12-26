// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.RectTransformEdgeDragger
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using frame8.Logic.Misc.Other.Extensions;

namespace Com.ForbiddenByte.OSA.Util
{
    public class RectTransformEdgeDragger : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IPointerUpHandler
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _DraggedRectTransform;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform.Edge _DraggedEdge;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _StartPoint;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _EndPoint;
        [global::UnityEngine.SerializeField]
        [global::UnityEngine.TooltipAttribute("Set to false if the dragger will be automatically dragged by the exact same amount, as a result of being a direct child of the dragged recttransform")]
        private bool _DragSelf = true;
        [global::UnityEngine.SerializeField]
        private float _DraggedRectTransformMinSize = 1f;
        [global::UnityEngine.SerializeField]
        private float _DraggedRectTransformMaxSize;
        private global::UnityEngine.RectTransform _RT;
        private global::UnityEngine.RectTransform _MyParent;
        private global::UnityEngine.Vector2 _StartDragPosInMySpace;
        private float _MyInitialInset;
        private float _DraggedRTInitialInset;
        private float _DraggedRTInitialSize;
        private global::UnityEngine.Canvas _Canvas;
        private bool _Dragging;
        public event global::System.Action TargetDragged;

        // PORTED_RVA: 0x903cd80
        public global::UnityEngine.RectTransform DraggedRectTransform
        {
            get => _DraggedRectTransform;
        }

        // PORTED_RVA: 0x903cd88
        public float DragNormalizedAmount
        {
            get => GetNormPosOnDraggingSegment(GetVEndpointStartToMe());
        }

        // PORTED_RVA: 0x903ce2c
        private float DragAreaSize
        {
            get => (_StartPoint.localPosition - _EndPoint.localPosition).magnitude;
        }

        // PORTED_RVA: 0x903ceec
        private void Awake()
        {
            _RT = transform as global::UnityEngine.RectTransform;
            _MyParent = _RT.parent as global::UnityEngine.RectTransform;
            if (_StartPoint.parent != _MyParent || _EndPoint.parent != _MyParent)
                throw new global::UnityEngine.UnityException("_StartPoint and _EndPoint should have the same parent as the dragger");

            var canvas = transform.parent.GetComponentInParent<global::UnityEngine.Canvas>();
            _Canvas = canvas;
            while (canvas && canvas.transform.parent)
            {
                _Canvas = canvas;
                canvas = canvas.transform.parent.GetComponentInParent<global::UnityEngine.Canvas>();
            }
        }

        // PORTED_RVA: 0x903d19c
        private void Start()
        {
            Reinitialize();
        }

        // PORTED_RVA: 0x903d1a0
        public void Reinitialize()
        {
            _MyInitialInset = GetMyCurrentInsetFromDraggedEdge();
            _DraggedRTInitialInset = GetDraggedRTCurrentInsetFromDraggedEdge();
            _DraggedRTInitialSize = GetRTSize(_DraggedRectTransform);
        }

        // PORTED_RVA: 0x903d280
        void global::UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(global::UnityEngine.EventSystems.PointerEventData ped)
        {
            var localPos = global::frame8.Logic.Misc.Other.UIUtils8.Instance.WorldToCanvasLocalPosition(
                _Canvas,
                _RT.parent as global::UnityEngine.RectTransform,
                global::UnityEngine.Camera.main,
                _RT.position);
            _Dragging = localPos.HasValue;
            if (_Dragging)
            {
                _StartDragPosInMySpace = localPos.Value;
                if (!_DragSelf)
                    Reinitialize();
            }
        }

        // PORTED_RVA: 0x903d400
        void global::UnityEngine.EventSystems.IDragHandler.OnDrag(global::UnityEngine.EventSystems.PointerEventData ped)
        {
            if (!_Dragging)
                return;

            var cam = ped.pressEventCamera;
            if (!global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(_MyParent, ped.position, cam, out var localCurPos))
                return;
            if (!global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(_MyParent, ped.pressPosition, cam, out var localStartPos))
                return;

            var draggedParent = _DraggedRectTransform.parent as global::UnityEngine.RectTransform;
            if (!global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(draggedParent, ped.position, cam, out _))
                return;
            if (!global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(draggedParent, ped.pressPosition, cam, out _))
                return;

            var deltaVec = localCurPos - localStartPos;
            float normPos = GetNormPosOnDraggingSegment(GetVEndPointStartTo(_StartDragPosInMySpace + deltaVec));
            if (_DragSelf)
            {
                SetNormalizedPosition(normPos, true);
            }
            else
            {
                var positiveEdge = _DraggedEdge < global::UnityEngine.RectTransform.Edge.Top
                    ? global::UnityEngine.RectTransform.Edge.Left
                    : global::UnityEngine.RectTransform.Edge.Bottom;
                float delta = _DraggedEdge < global::UnityEngine.RectTransform.Edge.Top ? deltaVec.x : deltaVec.y;
                if (_DraggedEdge != positiveEdge)
                    delta = -delta;

                float newSize = _DraggedRTInitialSize - delta;
                float newInset = _DraggedRTInitialInset + delta;
                if (newSize < _DraggedRectTransformMinSize)
                {
                    float diff = _DraggedRectTransformMinSize - newSize;
                    newSize += diff;
                    newInset -= diff;
                }
                if (_DraggedRectTransformMaxSize != 0f && newSize > _DraggedRectTransformMaxSize)
                {
                    float diff = newSize - _DraggedRectTransformMaxSize;
                    newSize -= diff;
                    newInset += diff;
                }
                SetDraggedRTInsetAndSize(newInset, newSize);
            }

            if (TargetDragged != null)
                TargetDragged();
        }

        // PORTED_RVA: 0x903d828
        void global::UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
        }

        // PORTED_RVA: 0x903cda0
        private global::UnityEngine.Vector2 GetVEndpointStartToMe()
        {
            return (global::UnityEngine.Vector2)_RT.localPosition - (global::UnityEngine.Vector2)_EndPoint.localPosition;
        }

        // PORTED_RVA: 0x903d69c
        private global::UnityEngine.Vector2 GetVEndPointStartTo(global::UnityEngine.Vector2 localPoint)
        {
            return localPoint - (global::UnityEngine.Vector2)_EndPoint.localPosition;
        }

        // PORTED_RVA: 0x903cdc8
        private float GetNormPosOnDraggingSegment(global::UnityEngine.Vector2 vSegmentStartToPoint)
        {
            var segmentVector = (global::UnityEngine.Vector2)_StartPoint.localPosition - (global::UnityEngine.Vector2)_EndPoint.localPosition;
            return GetNormPosOnSegment(segmentVector, vSegmentStartToPoint);
        }

        // PORTED_RVA: 0x903d82c
        private float GetNormPosOnSegment(global::UnityEngine.Vector2 segmentVector, global::UnityEngine.Vector2 vSegmentStartToPoint)
        {
            float length = segmentVector.magnitude;
            float dot = global::UnityEngine.Vector2.Dot(segmentVector / length, vSegmentStartToPoint / length);
            return 1f - global::UnityEngine.Mathf.Clamp01(dot);
        }

        // PORTED_RVA: 0x903d6d4
        public void SetNormalizedPosition(float normalizedPos, bool updateDraggedRT)
        {
            transform.position = global::UnityEngine.Vector3.Lerp(_StartPoint.position, _EndPoint.position, normalizedPos);
            if (updateDraggedRT)
                UpdateDraggedRTFromDraggerPos();
        }

        // PORTED_RVA: 0x903d908
        private void UpdateDraggedRTFromDraggerPos()
        {
            float delta = GetMyCurrentInsetFromDraggedEdge() - _MyInitialInset;
            SetDraggedRTInsetAndSize(_DraggedRTInitialInset + delta, _DraggedRTInitialSize - delta);
        }

        // PORTED_RVA: 0x903d1e0
        private float GetDraggedRTCurrentInsetFromDraggedEdge()
        {
            return GetRTCurrentInsetFromDraggedEdge(_DraggedRectTransform);
        }

        // PORTED_RVA: 0x903d1d8
        private float GetMyCurrentInsetFromDraggedEdge()
        {
            return GetRTCurrentInsetFromDraggedEdge(_RT);
        }

        // PORTED_RVA: 0x903d938
        private float GetRTCurrentInsetFromDraggedEdge(global::UnityEngine.RectTransform rt)
        {
            return rt.GetInsetFromParentEdge(rt.parent as global::UnityEngine.RectTransform, _DraggedEdge);
        }

        // PORTED_RVA: 0x903d1e8
        private float GetRTSize(global::UnityEngine.RectTransform rt)
        {
            if (_DraggedEdge < global::UnityEngine.RectTransform.Edge.Top)
                return _DraggedRectTransform.rect.width;
            return _DraggedRectTransform.rect.height;
        }

        // PORTED_RVA: 0x903d7ac
        private void SetDraggedRTInsetAndSize(float inset, float size)
        {
            _DraggedRectTransform.SetInsetAndSizeFromParentEdgeWithCurrentAnchors(_DraggedEdge, inset, size);
        }

        // PORTED_RVA: 0x903d9ec
        public RectTransformEdgeDragger()
        {
        }
    }
}
