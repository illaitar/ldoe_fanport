// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.ToolTipDemo
using Extensions;

namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class ToolTipDemo : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.RectTransform ParentCanvasRect;
        public global::UnityEngine.Camera UICamera;
        public global::UnityEngine.RectTransform InCanvasMousePointer;
        public global::UnityEngine.RectTransform ToolTipRect;
        public global::UnityEngine.RectTransform LastToolTipRect;
        public global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipConfig TooltipConfig;
        public global::UnityEngine.GameObject ZoneRectPrefab;
        public bool ShowLogs;
        public global::UnityEngine.Color ZoneColor;
        public bool ShowLastRect;
        public global::UnityEngine.Color LastRectColor;
        public bool AutoUpdatePositionForTooltip;
        private global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectData[] _rectDataArray;
        private global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectCalculationController _tooltipRectCalculationController;
        private global::System.Collections.Generic.List<global::UnityEngine.RectTransform> _zoneRectList;
        private bool _isInit;
        private global::Assets.Core.Game.Battle.Gui.Tooltip.TooltipManager _tooltipManager;

        // PORTED_RVA: 0x4c8ab14
        private void Awake()
        {
            Init(null, null);
        }

        // PORTED_RVA: 0x4c8ab20
        public void Init(global::Assets.Core.Game.Battle.Gui.Tooltip.TooltipManager tooltipManager, global::UnityEngine.RectTransform pointer)
        {
            if (_isInit || TooltipConfig == null)
            {
                return;
            }

            if (pointer != null)
            {
                InCanvasMousePointer = pointer;
            }

            _tooltipManager = tooltipManager;
            for (int i = 0; i < TooltipConfig.RectRuleList.Length; i++)
            {
                global::UnityEngine.RectTransform rectTransform = global::UnityEngine.Object.Instantiate(ZoneRectPrefab).transform as global::UnityEngine.RectTransform;
                rectTransform.SetParent(gameObject.transform, false);
                rectTransform.anchorMin = global::UnityEngine.Vector2.zero;
                rectTransform.anchorMax = global::UnityEngine.Vector2.zero;
                rectTransform.pivot = global::UnityEngine.Vector2.zero;
                _zoneRectList.Add(rectTransform);
            }

            _tooltipRectCalculationController.OnCalculateRectsEvent += OnCalculateRectsEvent;
            _tooltipRectCalculationController.Init(TooltipConfig);
            _isInit = true;
        }

        // PORTED_RVA: 0x4c8b198
        public void SetLastRect(global::UnityEngine.RectTransform lastRect)
        {
            if (lastRect != null)
            {
                LastToolTipRect = lastRect;
            }

            LastToolTipRect.anchorMin = global::UnityEngine.Vector2.zero;
            LastToolTipRect.anchorMax = global::UnityEngine.Vector2.zero;
            LastToolTipRect.pivot = global::UnityEngine.Vector2.zero;
        }

        // PORTED_RVA: 0x4c8b2d8
        public void Dispose()
        {
            foreach (global::UnityEngine.RectTransform rect in _zoneRectList)
            {
                global::UnityEngine.Object.Destroy(rect.gameObject);
            }

            _zoneRectList = null;
        }

        // PORTED_RVA: 0x4c8b44c
        private void OnCalculateRectsEvent(object sender, global::System.ValueTuple<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2> data)
        {
            global::UnityEngine.RectTransform rectTransform = _zoneRectList[data.Item1];
            rectTransform.anchoredPosition = data.Item2;
            rectTransform.sizeDelta = data.Item3;
            rectTransform.GetComponent<global::UnityEngine.UI.Image>().color = ZoneColor;
        }

        // PORTED_RVA: 0x4c8b50c
        private void LateUpdate()
        {
            if (!_isInit)
            {
                return;
            }

            global::UnityEngine.Vector2 pointerPos = global::UnityEngine.InputSystem.Pointer.current.position.value;
            global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(ParentCanvasRect, pointerPos, UICamera, out global::UnityEngine.Vector2 localPoint);
            if (InCanvasMousePointer != null)
            {
                InCanvasMousePointer.anchoredPosition = localPoint;
            }

            if (_tooltipManager != null)
            {
                ToolTipRect = _tooltipManager.CurrentShown is global::Assets.Core.Game.Battle.Gui.Tooltips.IUguiTooltipView uguiTooltipView
                    ? uguiTooltipView.ContentRect
                    : null;
            }

            global::UnityEngine.Vector2 tooltipPos = _tooltipRectCalculationController.CalculateTooltip(ParentCanvasRect, ToolTipRect, localPoint);
            if (AutoUpdatePositionForTooltip && ToolTipRect != null)
            {
                ToolTipRect.anchoredPosition = tooltipPos;
            }

            if (ShowLastRect)
            {
                LastToolTipRect.gameObject.SetSafeActive(true);
                if (ToolTipRect != null)
                {
                    LastToolTipRect.anchoredPosition = tooltipPos;
                    LastToolTipRect.GetComponent<global::UnityEngine.UI.Image>().color = LastRectColor;
                    LastToolTipRect.sizeDelta = ToolTipRect.sizeDelta;
                }
            }
            else if (LastToolTipRect != null)
            {
                LastToolTipRect.gameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4c8be80
        public ToolTipDemo()
        {
            _tooltipRectCalculationController = new global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectCalculationController();
            _zoneRectList = new global::System.Collections.Generic.List<global::UnityEngine.RectTransform>();
        }
    }
}
