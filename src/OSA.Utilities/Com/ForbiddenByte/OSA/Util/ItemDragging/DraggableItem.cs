// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util.ItemDragging
{
    [global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Graphic))]
    public class DraggableItem : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IInitializePotentialDragHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IPointerUpHandler
    {
        public enum StateEnum
        {
            WAITING_FOR_PRESS = 0,
            BUSY_DELEGATING_DRAG_TO_PARENT = 1,
            PRESSING__WAITING_FOR_LONG_CLICK = 2,
            AFTER_LONG_CLICK_DRAG_DECLINED__WAITING_TO_BEGIN_DRAG = 3,
            AFTER_LONG_CLICK_DRAG_ACCEPTED__WAITING_TO_BEGIN_DRAG = 4,
            DRAGGING = 5,
        }

        private enum VisualMode
        {
            NONE = 0,
            OVER_OWNER_OR_OUTSIDE = 1,
            OVER_POTENTIAL_NEW_OWNER = -1,
        }

        public class OrphanedItemBundle
        {
            public global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.IDragDropListener previousOwner;
            public object views;
            public object model;

            // PORTED_RVA: 0x9041cbc
            public OrphanedItemBundle()
            {
            }
        }

        public interface IDragDropListener
        {
            bool OnPrepareToDragItem(global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem item);
            void OnBeginDragItem(global::UnityEngine.EventSystems.PointerEventData eventData);
            void OnDraggedItem(global::UnityEngine.EventSystems.PointerEventData eventData);
            global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.OrphanedItemBundle OnDroppedItem(global::UnityEngine.EventSystems.PointerEventData eventData);
            bool OnDroppedExternalItem(global::UnityEngine.EventSystems.PointerEventData eventData, global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem orphanedItemWithBundle);
        }

        public float longClickTime = 0.7f;
        public global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.IDragDropListener dragDropListener;
        private global::UnityEngine.EventSystems.IInitializePotentialDragHandler _ParentToDelegateDragEventsTo;
        private global::UnityEngine.Vector2 _CurrentOnDragEventWorldPosition;
        private global::UnityEngine.Vector2 _DistancePointerToDraggedInCanvasSpace;
        private global::UnityEngine.Camera _CurrentPressEventCamera;
        private global::UnityEngine.RectTransform _RT;
        private global::UnityEngine.Canvas _Canvas;
        private global::UnityEngine.UI.GraphicRaycaster _GraphicRaycaster;
        private global::UnityEngine.RectTransform _CanvasRT;
        private global::UnityEngine.Vector2 _CurrentPressEventWorldPosition;
        private float _PressedTime;
        private global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum _State;
        private global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.OrphanedItemBundle _OrphanedBundle;
        private global::UnityEngine.EventSystems.EventSystem _EventSystem;

        // PORTED_RVA: 0x90405f8
        public global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum State
        {
            get => _State;
        }

        // PORTED_RVA: 0x9040600
        public global::UnityEngine.RectTransform RT
        {
            get => _RT;
        }

        // PORTED_RVA: 0x9040608
        public global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.OrphanedItemBundle OrphanedBundle
        {
            get => _OrphanedBundle;
        }

        // PORTED_RVA: 0x9040610
        public global::UnityEngine.Vector2 CurrentOnDragEventWorldPosition
        {
            get => _CurrentOnDragEventWorldPosition;
        }

        // PORTED_RVA: 0x9040618
        public global::UnityEngine.Vector2 DistancePointerToDraggedInCanvasSpace
        {
            get => _DistancePointerToDraggedInCanvasSpace;
        }

        // PORTED_RVA: 0x9040620
        public global::UnityEngine.Camera CurrentPressEventCamera
        {
            get => _CurrentPressEventCamera;
        }

        // PORTED_RVA: 0x9040628
        private global::UnityEngine.EventSystems.EventSystem GetOrFindEventSystem()
        {
            if (_EventSystem == null)
                _EventSystem = global::UnityEngine.Object.FindObjectOfType<global::UnityEngine.EventSystems.EventSystem>();
            return _EventSystem;
        }

        // PORTED_RVA: 0x90406d0
        private void Start()
        {
            _RT = transform as global::UnityEngine.RectTransform;
        }

        // PORTED_RVA: 0x9040750
        private void Update()
        {
            if (_State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.PRESSING__WAITING_FOR_LONG_CLICK
                && global::UnityEngine.Time.unscaledTime - _PressedTime >= longClickTime)
            {
                OnLongClick();
            }
        }

        // PORTED_RVA: 0x9040794
        private void OnLongClick()
        {
            EnterState_AfterLongClickDragAccepted_WaitingToBeginDrag();
            var eventSystem = GetOrFindEventSystem();
            if (!eventSystem)
            {
                EnterState_WaitingForPress();
                return;
            }

            var canvas = GetComponentInParent<global::UnityEngine.Canvas>();
            var raycaster = canvas.GetComponentInParent<global::UnityEngine.UI.GraphicRaycaster>();
            var results = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
            var ped = new global::UnityEngine.EventSystems.PointerEventData(eventSystem);
            ped.position = _CurrentPressEventWorldPosition;
            raycaster.Raycast(ped, results);

            bool foundSelf = false;
            foreach (var r in results)
            {
                if (r.gameObject == gameObject)
                {
                    foundSelf = true;
                    break;
                }
            }

            if (!foundSelf)
            {
                EnterState_AfterLongClickDragDeclined_WaitingToBeginDrag();
                return;
            }

            _Canvas = canvas;
            _CanvasRT = _Canvas.transform as global::UnityEngine.RectTransform;
            _GraphicRaycaster = raycaster;

            var worldPos = _RT.position;
            _RT.SetParent(_CanvasRT, false);
            _RT.position = worldPos;
            SetVisualMode(global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.VisualMode.OVER_OWNER_OR_OUTSIDE);

            if (dragDropListener != null && !dragDropListener.OnPrepareToDragItem(this))
                EnterState_AfterLongClickDragDeclined_WaitingToBeginDrag();
        }

        // PORTED_RVA: 0x9040d20
        public void CancelDragSilently()
        {
            EnterState_WaitingForPress();
        }

        // PORTED_RVA: 0x9040cd0
        private void SetVisualMode(global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.VisualMode mode)
        {
            var euler = _RT.localEulerAngles;
            euler.x = (int)mode * 10f;
            euler.z = (int)mode * 4f;
            _RT.localEulerAngles = euler;
        }

        // PORTED_RVA: 0x9040c18
        private void EnterState_WaitingForPress()
        {
            _ParentToDelegateDragEventsTo = null;
            _DistancePointerToDraggedInCanvasSpace = global::UnityEngine.Vector2.zero;
            _CurrentPressEventCamera = null;
            _Canvas = null;
            _CanvasRT = null;
            _GraphicRaycaster = null;
            SetVisualMode(global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.VisualMode.NONE);
            _State = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.WAITING_FOR_PRESS;
        }

        // PORTED_RVA: 0x9040c0c
        private void EnterState_AfterLongClickDragAccepted_WaitingToBeginDrag()
        {
            _State = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.AFTER_LONG_CLICK_DRAG_ACCEPTED__WAITING_TO_BEGIN_DRAG;
        }

        // PORTED_RVA: 0x9040cc4
        private void EnterState_AfterLongClickDragDeclined_WaitingToBeginDrag()
        {
            _State = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.AFTER_LONG_CLICK_DRAG_DECLINED__WAITING_TO_BEGIN_DRAG;
        }

        // PORTED_RVA: 0x9040d24
        private void EnterState_BusyDelegatingDragEventToParent()
        {
            _State = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.BUSY_DELEGATING_DRAG_TO_PARENT;
        }

        // PORTED_RVA: 0x9040d30
        void global::UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left
                && _State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.WAITING_FOR_PRESS)
            {
                _State = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.PRESSING__WAITING_FOR_LONG_CLICK;
                _CurrentPressEventWorldPosition = eventData.position;
                _PressedTime = global::UnityEngine.Time.unscaledTime;
            }
        }

        // PORTED_RVA: 0x9040d78
        void global::UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button != global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
                return;

            if (_State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.AFTER_LONG_CLICK_DRAG_ACCEPTED__WAITING_TO_BEGIN_DRAG
                || _State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.DRAGGING)
            {
                var raycaster = _GraphicRaycaster;
                EnterState_WaitingForPress();
                DropAndCheckForOrphaned(eventData, raycaster);
            }
            else if (_State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.PRESSING__WAITING_FOR_LONG_CLICK)
            {
                EnterState_WaitingForPress();
            }
        }

        // PORTED_RVA: 0x9041168
        void global::UnityEngine.EventSystems.IInitializePotentialDragHandler.OnInitializePotentialDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _ParentToDelegateDragEventsTo = null;
            if (!_RT.parent)
                return;

            _ParentToDelegateDragEventsTo = _RT.parent.GetComponentInParent(typeof(global::UnityEngine.EventSystems.IInitializePotentialDragHandler)) as global::UnityEngine.EventSystems.IInitializePotentialDragHandler;
            if (_ParentToDelegateDragEventsTo != null)
                _ParentToDelegateDragEventsTo.OnInitializePotentialDrag(eventData);
        }

        // PORTED_RVA: 0x9041318
        void global::UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left
                && _State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.AFTER_LONG_CLICK_DRAG_ACCEPTED__WAITING_TO_BEGIN_DRAG)
            {
                _CurrentPressEventCamera = eventData.pressEventCamera;
                var screenPos = global::frame8.Logic.Misc.Other.UIUtils8.Instance.WorldToScreenPointForCanvas(_Canvas, eventData.pressEventCamera, _RT.position);
                _State = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.DRAGGING;
                _DistancePointerToDraggedInCanvasSpace = screenPos - eventData.position;

                if (dragDropListener == null)
                {
                    if (_OrphanedBundle == null)
                        global::UnityEngine.Debug.Log("OnBeginDrag: dragDropListener is null, but the item is not orphaned (_OrphanedBundle is null)");
                    return;
                }

                dragDropListener.OnBeginDragItem(eventData);
                return;
            }

            if (_State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.WAITING_FOR_PRESS
                || _State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.PRESSING__WAITING_FOR_LONG_CLICK
                || _State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.AFTER_LONG_CLICK_DRAG_DECLINED__WAITING_TO_BEGIN_DRAG)
            {
                var parentBegin = _ParentToDelegateDragEventsTo as global::UnityEngine.EventSystems.IBeginDragHandler;
                if (parentBegin == null)
                {
                    EnterState_WaitingForPress();
                    return;
                }

                EnterState_BusyDelegatingDragEventToParent();
                parentBegin.OnBeginDrag(eventData);
            }
        }

        // PORTED_RVA: 0x90415c0
        void global::UnityEngine.EventSystems.IDragHandler.OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left
                && _State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.DRAGGING)
            {
                _CurrentOnDragEventWorldPosition = eventData.position;
                global::UnityEngine.RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    _CanvasRT,
                    eventData.position + _DistancePointerToDraggedInCanvasSpace,
                    eventData.pressEventCamera,
                    out var worldPos);
                _RT.position = worldPos;

                if (dragDropListener == null && _OrphanedBundle == null)
                {
                    global::UnityEngine.Debug.Log("OnBeginDrag: dragDropListener is null, but the item is not orphaned (_OrphanedBundle is null)");
                    return;
                }

                var listeners = RaycastForDragDropListeners(_GraphicRaycaster, eventData);
                global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.VisualMode mode;
                if (listeners.Count == 0)
                    mode = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.VisualMode.OVER_OWNER_OR_OUTSIDE;
                else if (dragDropListener == null)
                    mode = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.VisualMode.OVER_POTENTIAL_NEW_OWNER;
                else if (listeners.Contains(dragDropListener))
                    mode = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.VisualMode.OVER_OWNER_OR_OUTSIDE;
                else
                    mode = global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.VisualMode.OVER_POTENTIAL_NEW_OWNER;

                SetVisualMode(mode);
                if (dragDropListener != null)
                    dragDropListener.OnDraggedItem(eventData);
                return;
            }

            if (_State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.BUSY_DELEGATING_DRAG_TO_PARENT)
            {
                var parentDrag = _ParentToDelegateDragEventsTo as global::UnityEngine.EventSystems.IDragHandler;
                if (parentDrag != null)
                    parentDrag.OnDrag(eventData);
            }
        }

        // PORTED_RVA: 0x9041b8c
        void global::UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left
                && _State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.DRAGGING)
            {
                var raycaster = _GraphicRaycaster;
                EnterState_WaitingForPress();
                DropAndCheckForOrphaned(eventData, raycaster);
                return;
            }

            if (_State == global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.StateEnum.BUSY_DELEGATING_DRAG_TO_PARENT)
            {
                var parentEnd = _ParentToDelegateDragEventsTo as global::UnityEngine.EventSystems.IEndDragHandler;
                EnterState_WaitingForPress();
                if (parentEnd != null)
                    parentEnd.OnEndDrag(eventData);
            }
        }

        // PORTED_RVA: 0x9040df0
        private void DropAndCheckForOrphaned(global::UnityEngine.EventSystems.PointerEventData eventData, global::UnityEngine.UI.GraphicRaycaster raycaster)
        {
            bool alreadyOrphaned = false;
            if (dragDropListener == null)
            {
                if (_OrphanedBundle == null)
                    global::UnityEngine.Object.Destroy(gameObject);
                alreadyOrphaned = true;
            }

            if (dragDropListener != null)
            {
                _OrphanedBundle = dragDropListener.OnDroppedItem(eventData);
                if (_OrphanedBundle == null)
                    return;
                if (dragDropListener != null)
                    throw new global::System.InvalidOperationException("When orphaned, dragDropListener should be set to null");
                alreadyOrphaned = false;
            }

            var listeners = RaycastForDragDropListeners(raycaster, eventData);
            bool adopted = false;
            foreach (var listener in listeners)
            {
                if (!alreadyOrphaned && _OrphanedBundle.previousOwner != null && listener == _OrphanedBundle.previousOwner)
                    continue;
                adopted = listener.OnDroppedExternalItem(eventData, this);
            }

            if (adopted)
            {
                if (dragDropListener == null)
                    throw new global::System.InvalidOperationException("When adopting an orphaned item, dragDropListener should be set to the new owner");
                _OrphanedBundle = null;
            }
        }

        // PORTED_RVA: 0x9041898
        private global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.IDragDropListener> RaycastForDragDropListeners(global::UnityEngine.UI.GraphicRaycaster raycaster, global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            var found = new global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.IDragDropListener>();
            var results = new global::System.Collections.Generic.List<global::UnityEngine.EventSystems.RaycastResult>();
            raycaster.Raycast(eventData, results);
            foreach (var r in results)
            {
                var listener = r.gameObject.GetComponent(typeof(global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.IDragDropListener)) as global::Com.ForbiddenByte.OSA.Util.ItemDragging.DraggableItem.IDragDropListener;
                if (listener != null)
                    found.Add(listener);
            }
            return found;
        }

        // PORTED_RVA: 0x9041ca8
        public DraggableItem()
        {
        }
    }
}
