// PORTED_CLASS: UnityEngine.UI.Extensions.UIScrollToSelection
using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(ScrollRect))]
    [AddComponentMenu("UI/Extensions/UIScrollToSelection")]
    public class UIScrollToSelection : MonoBehaviour
    {
        public enum ScrollType
        {
            VERTICAL = 0,
            HORIZONTAL = 1,
            BOTH = 2
        }

        [Header("[ Settings ]")]
        [SerializeField]
        private ScrollType scrollDirection;

        [SerializeField]
        private float scrollSpeed = 10f;

        [Header("[ Input ]")]
        [SerializeField]
        private bool cancelScrollOnInput;

        [SerializeField]
        private List<KeyCode> cancelScrollKeycodes = new List<KeyCode>();

        protected RectTransform LayoutListGroup
        {
            // PORTED_RVA: 0x957fe7c
            get => (TargetScrollRect != null) ? TargetScrollRect.content : null;
        }

        protected ScrollType ScrollDirection
        {
            // PORTED_RVA: 0x957fefc
            get => scrollDirection;
        }

        protected float ScrollSpeed
        {
            // PORTED_RVA: 0x957ff04
            get => scrollSpeed;
        }

        protected bool CancelScrollOnInput
        {
            // PORTED_RVA: 0x957ff0c
            get => cancelScrollOnInput;
        }

        protected List<KeyCode> CancelScrollKeycodes
        {
            // PORTED_RVA: 0x957ff14
            get => cancelScrollKeycodes;
        }

        protected RectTransform ScrollWindow
        {
            // PORTED_RVA: 0x957ff1c
            get;
            // PORTED_RVA: 0x957ff24
            set;
        }

        protected ScrollRect TargetScrollRect
        {
            // PORTED_RVA: 0x957ff2c
            get;
            // PORTED_RVA: 0x957ff34
            set;
        }

        protected EventSystem CurrentEventSystem
        {
            // PORTED_RVA: 0x957ff3c
            get => EventSystem.current;
        }

        protected GameObject LastCheckedGameObject
        {
            // PORTED_RVA: 0x957ff8c
            get;
            // PORTED_RVA: 0x957ff94
            set;
        }

        protected GameObject CurrentSelectedGameObject
        {
            // PORTED_RVA: 0x957ff9c
            get => EventSystem.current.currentSelectedGameObject;
        }

        protected RectTransform CurrentTargetRectTransform
        {
            // PORTED_RVA: 0x957fffc
            get;
            // PORTED_RVA: 0x9580004
            set;
        }

        protected bool IsManualScrollingAvailable
        {
            // PORTED_RVA: 0x958000c
            get;
            // PORTED_RVA: 0x9580014
            set;
        }

        // PORTED_RVA: 0x958001c
        protected virtual void Awake()
        {
            TargetScrollRect = GetComponent<ScrollRect>();
            ScrollWindow = TargetScrollRect.GetComponent<RectTransform>();
        }

        // PORTED_RVA: 0x95800b0
        protected virtual void Start()
        {
        }

        // PORTED_RVA: 0x95800b4
        protected virtual void Update()
        {
            UpdateReferences();
            CheckIfScrollingShouldBeLocked();
            ScrollRectToLevelSelection();
        }

        // PORTED_RVA: 0x95800d4
        private void UpdateReferences()
        {
            if (CurrentSelectedGameObject != LastCheckedGameObject)
            {
                CurrentTargetRectTransform = ((CurrentSelectedGameObject != null) ? CurrentSelectedGameObject.GetComponent<RectTransform>() : null);
                if (CurrentSelectedGameObject != null && CurrentSelectedGameObject.transform.parent == LayoutListGroup.transform)
                {
                    IsManualScrollingAvailable = false;
                }
            }
            LastCheckedGameObject = CurrentSelectedGameObject;
        }

        // PORTED_RVA: 0x9580264
        private void CheckIfScrollingShouldBeLocked()
        {
            if (!CancelScrollOnInput || IsManualScrollingAvailable)
            {
                return;
            }
            for (int i = 0; i < CancelScrollKeycodes.Count; i++)
            {
                if (Input.GetKeyDown(CancelScrollKeycodes[i]))
                {
                    IsManualScrollingAvailable = true;
                    break;
                }
            }
        }

        // PORTED_RVA: 0x9580308
        private void ScrollRectToLevelSelection()
        {
            if (TargetScrollRect == null || LayoutListGroup == null || ScrollWindow == null || IsManualScrollingAvailable)
            {
                return;
            }
            RectTransform currentTargetRectTransform = CurrentTargetRectTransform;
            if (!(currentTargetRectTransform == null) && !(currentTargetRectTransform.transform.parent != LayoutListGroup.transform))
            {
                switch (ScrollDirection)
                {
                    case ScrollType.VERTICAL:
                        UpdateVerticalScrollPosition(currentTargetRectTransform);
                        break;
                    case ScrollType.HORIZONTAL:
                        UpdateHorizontalScrollPosition(currentTargetRectTransform);
                        break;
                    case ScrollType.BOTH:
                        UpdateVerticalScrollPosition(currentTargetRectTransform);
                        UpdateHorizontalScrollPosition(currentTargetRectTransform);
                        break;
                }
            }
        }

        // PORTED_RVA: 0x95804bc
        private void UpdateVerticalScrollPosition(RectTransform selection)
        {
            float position = 0f - selection.anchoredPosition.y;
            float height = selection.rect.height;
            float height2 = ScrollWindow.rect.height;
            float y = LayoutListGroup.anchoredPosition.y;
            float scrollOffset = GetScrollOffset(position, y, height, height2);
            TargetScrollRect.verticalNormalizedPosition += scrollOffset / LayoutListGroup.rect.height * Time.deltaTime * scrollSpeed;
        }

        // PORTED_RVA: 0x95805f0
        private void UpdateHorizontalScrollPosition(RectTransform selection)
        {
            float x = selection.anchoredPosition.x;
            float width = selection.rect.width;
            float width2 = ScrollWindow.rect.width;
            float listAnchorPosition = 0f - LayoutListGroup.anchoredPosition.x;
            float num = 0f - GetScrollOffset(x, listAnchorPosition, width, width2);
            TargetScrollRect.horizontalNormalizedPosition += num / LayoutListGroup.rect.width * Time.deltaTime * scrollSpeed;
        }

        // PORTED_RVA: 0x9580724
        private float GetScrollOffset(float position, float listAnchorPosition, float targetLength, float maskLength)
        {
            if (position < listAnchorPosition)
            {
                return listAnchorPosition - position;
            }
            if (position + targetLength > listAnchorPosition + maskLength)
            {
                return listAnchorPosition + maskLength - (position + targetLength);
            }
            return 0f;
        }

        // PORTED_RVA: 0x9580750
        public UIScrollToSelection()
        {
        }
    }
}
