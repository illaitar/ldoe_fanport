// PORTED_CLASS: UnityEngine.UI.Extensions.SelectionBox
using System;
using System.Collections.Generic;
using UnityEngine.Events;

#pragma warning disable 0618

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(Canvas))]
    [AddComponentMenu("UI/Extensions/Selection Box")]
    public class SelectionBox : MonoBehaviour
    {
        public class SelectionEvent : UnityEvent<IBoxSelectable[]>
        {
            // PORTED_RVA: 0x9575ae0
            public SelectionEvent()
            {
            }
        }

        public Color color;

        public Sprite art;

        private Vector2 origin;

        public RectTransform selectionMask;

        private RectTransform boxRect;

        private IBoxSelectable[] selectables;

        private MonoBehaviour[] selectableGroup;

        private IBoxSelectable clickedBeforeDrag;

        private IBoxSelectable clickedAfterDrag;

        public SelectionEvent onSelectionChange = new SelectionEvent();

        // PORTED_RVA: 0x9573c54
        private void ValidateCanvas()
        {
            if (gameObject.GetComponent<Canvas>().renderMode != 0)
            {
                throw new Exception("SelectionBox component must be placed on a canvas in Screen Space Overlay mode.");
            }
            CanvasScaler component = gameObject.GetComponent<CanvasScaler>();
            if ((bool)component && component.enabled && (!Mathf.Approximately(component.scaleFactor, 1f) || component.uiScaleMode != 0))
            {
                Object.Destroy(component);
                Debug.LogWarning("SelectionBox component is on a gameObject with a Canvas Scaler component. As of now, Canvas Scalers without the default settings throw off the coordinates of the selection box. Canvas Scaler has been removed.");
            }
        }

        // PORTED_RVA: 0x9573e6c
        private void SetSelectableGroup(IEnumerable<MonoBehaviour> behaviourCollection)
        {
            if (behaviourCollection == null)
            {
                selectableGroup = null;
                return;
            }
            List<MonoBehaviour> list = new List<MonoBehaviour>();
            foreach (MonoBehaviour item in behaviourCollection)
            {
                if (item is IBoxSelectable)
                {
                    list.Add(item);
                }
            }
            selectableGroup = list.ToArray();
        }

        // PORTED_RVA: 0x9574258
        private void CreateBoxRect()
        {
            GameObject gameObject = new GameObject();
            gameObject.name = "Selection Box";
            gameObject.transform.parent = transform;
            gameObject.AddComponent<Image>();
            boxRect = gameObject.transform as RectTransform;
        }

        // PORTED_RVA: 0x9574384
        private void ResetBoxRect()
        {
            Image component = boxRect.GetComponent<Image>();
            component.color = color;
            component.sprite = art;
            origin = Vector2.zero;
            boxRect.anchoredPosition = Vector2.zero;
            boxRect.sizeDelta = Vector2.zero;
            boxRect.anchorMax = Vector2.zero;
            boxRect.anchorMin = Vector2.zero;
            boxRect.pivot = Vector2.zero;
            boxRect.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x957456c
        private void BeginSelection()
        {
            if (!Input.GetMouseButtonDown(0))
            {
                return;
            }
            boxRect.gameObject.SetActive(true);
            origin = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            if (!PointIsValidAgainstSelectionMask(origin))
            {
                ResetBoxRect();
                return;
            }
            boxRect.anchoredPosition = origin;
            MonoBehaviour[] array = (selectableGroup != null) ? selectableGroup : Object.FindObjectsOfType<MonoBehaviour>();
            List<IBoxSelectable> list = new List<IBoxSelectable>();
            MonoBehaviour[] array2 = array;
            foreach (MonoBehaviour monoBehaviour in array2)
            {
                IBoxSelectable boxSelectable = monoBehaviour as IBoxSelectable;
                if (boxSelectable != null)
                {
                    list.Add(boxSelectable);
                    if (!Input.GetKey(KeyCode.LeftShift))
                    {
                        boxSelectable.selected = false;
                    }
                }
            }
            selectables = list.ToArray();
            clickedBeforeDrag = GetSelectableAtMousePosition();
        }

        // PORTED_RVA: 0x9574868
        private bool PointIsValidAgainstSelectionMask(Vector2 screenPoint)
        {
            if (!selectionMask)
            {
                return true;
            }
            Camera screenPointCamera = GetScreenPointCamera(selectionMask);
            return RectTransformUtility.RectangleContainsScreenPoint(selectionMask, screenPoint, screenPointCamera);
        }

        // PORTED_RVA: 0x957493c
        private IBoxSelectable GetSelectableAtMousePosition()
        {
            if (!PointIsValidAgainstSelectionMask(Input.mousePosition))
            {
                return null;
            }
            IBoxSelectable[] array = selectables;
            foreach (IBoxSelectable boxSelectable in array)
            {
                RectTransform rectTransform = boxSelectable.transform as RectTransform;
                if ((bool)rectTransform)
                {
                    Camera screenPointCamera = GetScreenPointCamera(rectTransform);
                    if (RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition, screenPointCamera))
                    {
                        return boxSelectable;
                    }
                }
                else
                {
                    float magnitude = boxSelectable.transform.GetComponent<Renderer>().bounds.extents.magnitude;
                    if (Vector2.Distance(GetScreenPointOfSelectable(boxSelectable), Input.mousePosition) <= magnitude)
                    {
                        return boxSelectable;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x957508c
        private void DragSelection()
        {
            if (!Input.GetMouseButton(0) || !boxRect.gameObject.activeSelf)
            {
                return;
            }
            Vector2 vector = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            Vector2 vector2 = vector - origin;
            Vector2 anchoredPosition = origin;
            if (vector2.x < 0f)
            {
                anchoredPosition.x = vector.x;
                vector2.x = 0f - vector2.x;
            }
            if (vector2.y < 0f)
            {
                anchoredPosition.y = vector.y;
                vector2.y = 0f - vector2.y;
            }
            boxRect.anchoredPosition = anchoredPosition;
            boxRect.sizeDelta = vector2;
            IBoxSelectable[] array = selectables;
            foreach (IBoxSelectable boxSelectable in array)
            {
                Vector3 v = GetScreenPointOfSelectable(boxSelectable);
                boxSelectable.preSelected = RectTransformUtility.RectangleContainsScreenPoint(boxRect, v, null) && PointIsValidAgainstSelectionMask(v);
            }
            if (clickedBeforeDrag != null)
            {
                clickedBeforeDrag.preSelected = true;
            }
        }

        // PORTED_RVA: 0x9575328
        private void ApplySingleClickDeselection()
        {
            if (clickedBeforeDrag != null && clickedAfterDrag != null && clickedBeforeDrag.selected && clickedBeforeDrag.transform == clickedAfterDrag.transform)
            {
                clickedBeforeDrag.selected = false;
                clickedBeforeDrag.preSelected = false;
            }
        }

        // PORTED_RVA: 0x95755c8
        private void ApplyPreSelections()
        {
            IBoxSelectable[] array = selectables;
            foreach (IBoxSelectable boxSelectable in array)
            {
                if (boxSelectable.preSelected)
                {
                    boxSelectable.selected = true;
                    boxSelectable.preSelected = false;
                }
            }
        }

        // PORTED_RVA: 0x9574e28
        private Vector2 GetScreenPointOfSelectable(IBoxSelectable selectable)
        {
            RectTransform rectTransform = selectable.transform as RectTransform;
            if ((bool)rectTransform)
            {
                Camera screenPointCamera = GetScreenPointCamera(rectTransform);
                return RectTransformUtility.WorldToScreenPoint(screenPointCamera, selectable.transform.position);
            }
            return Camera.main.WorldToScreenPoint(selectable.transform.position);
        }

        // PORTED_RVA: 0x9574c94
        private Camera GetScreenPointCamera(RectTransform rectTransform)
        {
            Canvas canvas = null;
            RectTransform rectTransform2 = rectTransform;
            do
            {
                canvas = rectTransform2.GetComponent<Canvas>();
                if ((bool)canvas && !canvas.isRootCanvas)
                {
                    canvas = null;
                }
                rectTransform2 = (RectTransform)rectTransform2.parent;
            }
            while (canvas == null);
            switch (canvas.renderMode)
            {
                case RenderMode.ScreenSpaceOverlay:
                    return null;
                case RenderMode.ScreenSpaceCamera:
                    return (!canvas.worldCamera) ? Camera.main : canvas.worldCamera;
                default:
                    return Camera.main;
            }
        }

        // PORTED_RVA: 0x9575774
        public IBoxSelectable[] GetAllSelected()
        {
            if (selectables == null)
            {
                return new IBoxSelectable[0];
            }
            List<IBoxSelectable> list = new List<IBoxSelectable>();
            IBoxSelectable[] array = selectables;
            foreach (IBoxSelectable boxSelectable in array)
            {
                if (boxSelectable.selected)
                {
                    list.Add(boxSelectable);
                }
            }
            return list.ToArray();
        }

        // PORTED_RVA: 0x957596c
        private void EndSelection()
        {
            if (Input.GetMouseButtonUp(0) && boxRect.gameObject.activeSelf)
            {
                clickedAfterDrag = GetSelectableAtMousePosition();
                ApplySingleClickDeselection();
                ApplyPreSelections();
                ResetBoxRect();
                onSelectionChange.Invoke(GetAllSelected());
            }
        }

        // PORTED_RVA: 0x9575a38
        private void Start()
        {
            ValidateCanvas();
            CreateBoxRect();
            ResetBoxRect();
        }

        // PORTED_RVA: 0x9575a58
        private void Update()
        {
            BeginSelection();
            DragSelection();
            EndSelection();
        }

        // PORTED_RVA: 0x9575a78
        public SelectionBox()
        {
        }
    }
}
