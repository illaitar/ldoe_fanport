// PORTED_CLASS: UnityEngine.UI.Extensions.ReorderableList
using System;
using UnityEngine.Events;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    [AddComponentMenu("UI/Extensions/Re-orderable list")]
    public class ReorderableList : MonoBehaviour
    {
        [Serializable]
        public struct ReorderableListEventStruct
        {
            public GameObject DroppedObject;
            public int FromIndex;
            public ReorderableList FromList;
            public bool IsAClone;
            public GameObject SourceObject;
            public int ToIndex;
            public ReorderableList ToList;
        }

        [Serializable]
        public class ReorderableListHandler : UnityEvent<ReorderableListEventStruct>
        {
            // PORTED_RVA: 0x9571640
            public ReorderableListHandler()
            {
            }
        }

        [Tooltip("Child container with re-orderable items in a layout group")]
        public LayoutGroup ContentLayout;
        [Tooltip("Parent area to draw the dragged element on top of containers. Defaults to the root Canvas")]
        public RectTransform DraggableArea;
        [Tooltip("Can items be dragged from the container?")]
        public bool IsDraggable = true;
        [Tooltip("Should the draggable components be removed or cloned?")]
        public bool CloneDraggedObject;
        [Tooltip("Can new draggable items be dropped in to the container?")]
        public bool IsDropable = true;
        [Header("UI Re-orderable Events")]
        public ReorderableListHandler OnElementDropped = new ReorderableListHandler();
        public ReorderableListHandler OnElementGrabbed = new ReorderableListHandler();
        public ReorderableListHandler OnElementRemoved = new ReorderableListHandler();
        private RectTransform _content;
        private ReorderableListContent _listContent;

        public RectTransform Content
        {
            // PORTED_RVA: 0x9570efc
            get
            {
                if (_content == null)
                {
                    _content = ContentLayout.GetComponent<RectTransform>();
                }
                return _content;
            }
        }

        // PORTED_RVA: 0x9570fa4
        private Canvas GetCanvas()
        {
            Transform parent = transform;
            Canvas canvas = null;
            int num = 100;
            int num2 = 0;
            while (canvas == null && num2 < num)
            {
                canvas = parent.gameObject.GetComponent<Canvas>();
                if (canvas == null)
                {
                    parent = parent.parent;
                }
                num2++;
            }
            return canvas;
        }

        // PORTED_RVA: 0x95710ac
        private void Awake()
        {
            if (ContentLayout == null)
            {
                Debug.LogError("You need to have a child LayoutGroup content set for the list: " + name, gameObject);
                return;
            }
            if (DraggableArea == null)
            {
                DraggableArea = transform.root.GetComponentInChildren<Canvas>().GetComponent<RectTransform>();
            }
            if (IsDropable && !GetComponent<Graphic>())
            {
                Debug.LogError("You need to have a Graphic control (such as an Image) for the list [" + name + "] to be droppable", gameObject);
                return;
            }
            if (GetCanvas().renderMode != 0)
            {
                Debug.LogError("The ReOrderable List is only supported on a Screenspace-Overlay Canvas at the moment");
            }
            _listContent = ContentLayout.gameObject.AddComponent<ReorderableListContent>();
            _listContent.Init(this);
        }

        // PORTED_RVA: 0x95714ac
        public void TestReOrderableListTarget(ReorderableListEventStruct item)
        {
            Debug.Log("Event Received");
            Debug.Log("Hello World, is my item a clone? [" + item.IsAClone + "]");
        }

        // PORTED_RVA: 0x957158c
        public ReorderableList()
        {
        }
    }
}
