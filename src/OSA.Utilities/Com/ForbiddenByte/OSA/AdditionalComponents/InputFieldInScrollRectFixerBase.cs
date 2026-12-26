// PORTED_CLASS: Com.ForbiddenByte.OSA.AdditionalComponents.InputFieldInScrollRectFixerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.AdditionalComponents
{
    public abstract class InputFieldInScrollRectFixerBase : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IInitializePotentialDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IScrollHandler
    {
        protected global::UnityEngine.UI.Selectable _InputField;
        private global::UnityEngine.UI.Image _ImageOnMeIfChild;
        private const string CHILD_NAME = "InputFieldFixer-Child";
        private bool _IAmChild;
        private bool _DragInProgress;

        // PORTED_RVA: 0x9038db8
        protected virtual void Awake()
        {
            _InputField = GetComponent<global::UnityEngine.UI.Selectable>();
            _IAmChild = _InputField == null;
            if (_IAmChild)
            {
                InitAsChild();
            }
            else
            {
                CacheMethods();
                InitAsParent();
            }
        }

        protected abstract void CacheMethods();

        // PORTED_RVA: 0x9039454
        private void OnDisable()
        {
            _DragInProgress = false;
        }

        // PORTED_RVA: 0x90391e4
        private void InitAsParent()
        {
            var image = _InputField.image;
            if (image)
                image.raycastTarget = false;

            if (transform.Find(CHILD_NAME) == null)
            {
                var childGO = new global::UnityEngine.GameObject(CHILD_NAME, typeof(global::UnityEngine.RectTransform));
                var childRT = childGO.transform as global::UnityEngine.RectTransform;
                childRT.SetParent(_InputField.transform, false);
                childGO.AddComponent(GetType());
            }

            global::UnityEngine.Object.Destroy(this);
        }

        // PORTED_RVA: 0x9038e90
        private void InitAsChild()
        {
            name = CHILD_NAME;
            _InputField = transform.parent.GetComponent<global::UnityEngine.UI.Selectable>();
            if (!_InputField)
                throw new global::System.InvalidOperationException("Child InputFieldInScrollRectFixer: InputField not found in parent");

            CacheMethods();

            var parentImage = _InputField.image;
            if (!parentImage)
                throw new global::System.InvalidOperationException("Child InputFieldInScrollRectFixer: InputField must have an image attached (can be invisible)");

            _ImageOnMeIfChild = GetComponent<global::UnityEngine.UI.Image>();
            if (!_ImageOnMeIfChild)
            {
                _ImageOnMeIfChild = gameObject.AddComponent<global::UnityEngine.UI.Image>();
                _ImageOnMeIfChild.sprite = parentImage.sprite;
            }

            var rt = transform as global::UnityEngine.RectTransform;
            rt.SetAsLastSibling();
            rt.anchorMin = global::UnityEngine.Vector2.zero;
            rt.anchorMax = global::UnityEngine.Vector2.one;
            rt.sizeDelta = global::UnityEngine.Vector2.zero;
            _ImageOnMeIfChild.color = global::UnityEngine.Color.clear;
        }

        protected abstract void ActivateInputField();
        protected abstract bool IsInputFieldFocused();

        // PORTED_RVA: 0x903945c
        void global::UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            var handler = GetInputFieldIfActiveOrNextComponentInItsParents<global::UnityEngine.EventSystems.IPointerDownHandler>();
            if (handler != null)
                handler.OnPointerDown(eventData);
        }

        // PORTED_RVA: 0x9039538
        void global::UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            var handler = GetInputFieldIfActiveOrNextComponentInItsParents<global::UnityEngine.EventSystems.IPointerUpHandler>();
            if (handler != null)
                handler.OnPointerUp(eventData);
        }

        // PORTED_RVA: 0x9039614
        void global::UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (InputFieldActiveAndFocused())
            {
                ((global::UnityEngine.EventSystems.IPointerClickHandler)_InputField).OnPointerClick(eventData);
                return;
            }

            if (_DragInProgress)
                return;

            if (eventData.dragging && global::UnityEngine.Vector2.Distance(eventData.pressPosition, eventData.position) > global::UnityEngine.EventSystems.EventSystem.current.pixelDragThreshold)
                return;

            if (CanInputFieldBeFocused())
            {
                ActivateInputField();
                return;
            }

            var handler = GetComponentInInputFieldParents<global::UnityEngine.EventSystems.IPointerClickHandler>();
            if (handler != null)
                handler.OnPointerClick(eventData);
        }

        // PORTED_RVA: 0x90398e8
        void global::UnityEngine.EventSystems.IInitializePotentialDragHandler.OnInitializePotentialDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (InputFieldActiveAndFocused())
                return;

            var handler = GetComponentInInputFieldParents<global::UnityEngine.EventSystems.IInitializePotentialDragHandler>();
            if (handler != null)
                handler.OnInitializePotentialDrag(eventData);
        }

        // PORTED_RVA: 0x90399dc
        void global::UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _DragInProgress = true;
            var handler = GetInputFieldIfActiveOrNextComponentInItsParents<global::UnityEngine.EventSystems.IBeginDragHandler>();
            if (handler != null)
                handler.OnBeginDrag(eventData);
        }

        // PORTED_RVA: 0x9039ac0
        void global::UnityEngine.EventSystems.IDragHandler.OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            var handler = GetInputFieldIfActiveOrNextComponentInItsParents<global::UnityEngine.EventSystems.IDragHandler>();
            if (handler != null)
                handler.OnDrag(eventData);
        }

        // PORTED_RVA: 0x9039b9c
        void global::UnityEngine.EventSystems.IScrollHandler.OnScroll(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            var handler = GetInputFieldIfActiveOrNextComponentInItsParents<global::UnityEngine.EventSystems.IScrollHandler>();
            if (handler != null)
                handler.OnScroll(eventData);
        }

        // PORTED_RVA: 0x9039c78
        void global::UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _DragInProgress = false;
            var handler = GetInputFieldIfActiveOrNextComponentInItsParents<global::UnityEngine.EventSystems.IEndDragHandler>();
            if (handler != null)
                handler.OnEndDrag(eventData);
        }

        // PORTED_RVA: 0x9039870
        private bool InputFieldActiveAndFocused()
        {
            return CanInputFieldBeFocused() && IsInputFieldFocused();
        }

        // PORTED_RVA: 0x90398a4
        private bool CanInputFieldBeFocused()
        {
            return _InputField.isActiveAndEnabled && _InputField.interactable;
        }

        // PORTED_RVA: 0x66fd9d0
        private T GetInputFieldIfActiveOrNextComponentInItsParents<T>()
        {
            if (InputFieldActiveAndFocused())
                return (T)(object)_InputField;

            return GetComponentInInputFieldParents<T>();
        }

        // PORTED_RVA: 0x66fd7a8
        private T GetComponentInInputFieldParents<T>()
        {
            return (T)(object)_InputField.transform.parent.GetComponentInParent(typeof(T));
        }

        // PORTED_RVA: 0x9038db0
        protected InputFieldInScrollRectFixerBase()
        {
        }
    }
}
