// PORTED_CLASS: UnityEngine.UI.Extensions.ReorderableListElement
using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform))]
    public class ReorderableListElement : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
    {
        private readonly List<RaycastResult> _raycastResults = new List<RaycastResult>();
        private ReorderableList _currentReorderableListRaycasted;
        private RectTransform _draggingObject;
        private LayoutElement _draggingObjectLE;
        private Vector2 _draggingObjectOriginalSize;
        private RectTransform _fakeElement;
        private LayoutElement _fakeElementLE;
        private int _fromIndex;
        private bool _isDragging;
        private RectTransform _rect;
        private ReorderableList _reorderableList;

        // PORTED_RVA: 0x9572044
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_reorderableList == null)
            {
                return;
            }
            if (!_reorderableList.IsDraggable)
            {
                _draggingObject = null;
                return;
            }
            if (!_reorderableList.CloneDraggedObject)
            {
                _draggingObject = _rect;
                _fromIndex = _rect.GetSiblingIndex();
                if (_reorderableList.OnElementRemoved != null)
                {
                    _reorderableList.OnElementRemoved.Invoke(new ReorderableList.ReorderableListEventStruct
                    {
                        DroppedObject = _draggingObject.gameObject,
                        IsAClone = _reorderableList.CloneDraggedObject,
                        SourceObject = (_reorderableList.CloneDraggedObject ? gameObject : _draggingObject.gameObject),
                        FromList = _reorderableList,
                        FromIndex = _fromIndex
                    });
                }
            }
            else
            {
                GameObject gameObject = Object.Instantiate(this.gameObject);
                _draggingObject = gameObject.GetComponent<RectTransform>();
            }
            _draggingObjectOriginalSize = this.gameObject.GetComponent<RectTransform>().rect.size;
            _draggingObjectLE = _draggingObject.GetComponent<LayoutElement>();
            _draggingObject.SetParent(_reorderableList.DraggableArea, false);
            _draggingObject.SetAsLastSibling();
            GameObject gameObject2 = new GameObject("Fake");
            _fakeElement = gameObject2.AddComponent<RectTransform>();
            _fakeElementLE = _fakeElement.gameObject.AddComponent<LayoutElement>();
            RefreshSizes();
            if (_reorderableList.OnElementGrabbed != null)
            {
                _reorderableList.OnElementGrabbed.Invoke(new ReorderableList.ReorderableListEventStruct
                {
                    DroppedObject = _draggingObject.gameObject,
                    IsAClone = _reorderableList.CloneDraggedObject,
                    SourceObject = (_reorderableList.CloneDraggedObject ? this.gameObject : _draggingObject.gameObject),
                    FromList = _reorderableList,
                    FromIndex = _fromIndex
                });
            }
            _isDragging = true;
        }

        // PORTED_RVA: 0x95726c0
        public void OnDrag(PointerEventData eventData)
        {
            if (!_isDragging)
            {
                return;
            }
            _draggingObject.position = eventData.position;
            EventSystem.current.RaycastAll(eventData, _raycastResults);
            for (int i = 0; i < _raycastResults.Count; i++)
            {
                _currentReorderableListRaycasted = _raycastResults[i].gameObject.GetComponent<ReorderableList>();
                if (_currentReorderableListRaycasted != null)
                {
                    break;
                }
            }
            if (_currentReorderableListRaycasted == null || !_currentReorderableListRaycasted.IsDropable)
            {
                RefreshSizes();
                _fakeElement.transform.SetParent(_reorderableList.DraggableArea, false);
                return;
            }
            if (_fakeElement.parent != _currentReorderableListRaycasted)
            {
                _fakeElement.SetParent(_currentReorderableListRaycasted.Content, false);
            }
            float num = float.PositiveInfinity;
            int siblingIndex = 0;
            float num2 = 0f;
            for (int j = 0; j < _currentReorderableListRaycasted.Content.childCount; j++)
            {
                RectTransform component = _currentReorderableListRaycasted.Content.GetChild(j).GetComponent<RectTransform>();
                if (_currentReorderableListRaycasted.ContentLayout is VerticalLayoutGroup)
                {
                    num2 = Mathf.Abs(component.position.y - eventData.position.y);
                }
                else if (_currentReorderableListRaycasted.ContentLayout is HorizontalLayoutGroup)
                {
                    num2 = Mathf.Abs(component.position.x - eventData.position.x);
                }
                else if (_currentReorderableListRaycasted.ContentLayout is GridLayoutGroup)
                {
                    num2 = Mathf.Abs(component.position.x - eventData.position.x) + Mathf.Abs(component.position.y - eventData.position.y);
                }
                if (num2 < num)
                {
                    num = num2;
                    siblingIndex = j;
                }
            }
            RefreshSizes();
            _fakeElement.SetSiblingIndex(siblingIndex);
            _fakeElement.gameObject.SetActive(true);
        }

        // PORTED_RVA: 0x9572b14
        public void OnEndDrag(PointerEventData eventData)
        {
            _isDragging = false;
            if (_draggingObject != null)
            {
                if (_currentReorderableListRaycasted != null && _currentReorderableListRaycasted.IsDropable)
                {
                    RefreshSizes();
                    _draggingObject.SetParent(_currentReorderableListRaycasted.Content, false);
                    _draggingObject.SetSiblingIndex(_fakeElement.GetSiblingIndex());
                    if (_reorderableList.OnElementDropped != null)
                    {
                        _reorderableList.OnElementDropped.Invoke(new ReorderableList.ReorderableListEventStruct
                        {
                            DroppedObject = _draggingObject.gameObject,
                            IsAClone = _reorderableList.CloneDraggedObject,
                            SourceObject = (_reorderableList.CloneDraggedObject ? gameObject : _draggingObject.gameObject),
                            FromList = _reorderableList,
                            FromIndex = _fromIndex,
                            ToList = _currentReorderableListRaycasted,
                            ToIndex = _fakeElement.GetSiblingIndex() - 1
                        });
                    }
                }
                else if (_reorderableList.CloneDraggedObject)
                {
                    Object.Destroy(_draggingObject.gameObject);
                }
                else
                {
                    RefreshSizes();
                    _draggingObject.SetParent(_reorderableList.Content, false);
                    _draggingObject.SetSiblingIndex(_fromIndex);
                }
            }
            if (_fakeElement != null)
            {
                Object.Destroy(_fakeElement.gameObject);
            }
        }

        // PORTED_RVA: 0x95724f0
        private void RefreshSizes()
        {
            Vector2 sizeDelta = _draggingObjectOriginalSize;
            if (_currentReorderableListRaycasted != null && _currentReorderableListRaycasted.IsDropable && _currentReorderableListRaycasted.Content.childCount > 0)
            {
                Transform child = _currentReorderableListRaycasted.Content.GetChild(0);
                if (child != null)
                {
                    sizeDelta = child.GetComponent<RectTransform>().rect.size;
                }
            }
            _draggingObject.sizeDelta = sizeDelta;
            LayoutElement fakeElementLE = _fakeElementLE;
            float num = (_draggingObjectLE.preferredHeight = sizeDelta.y);
            fakeElementLE.preferredHeight = num;
            LayoutElement fakeElementLE2 = _fakeElementLE;
            num = (_draggingObjectLE.preferredWidth = sizeDelta.x);
            fakeElementLE2.preferredWidth = num;
        }

        // PORTED_RVA: 0x9571af4
        public void Init(ReorderableList reorderableList)
        {
            _reorderableList = reorderableList;
            _rect = GetComponent<RectTransform>();
        }

        // PORTED_RVA: 0x9572e18
        public ReorderableListElement()
        {
        }
    }
}
