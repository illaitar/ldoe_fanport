// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectCalculationController
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class TooltipRectCalculationController
    {
        private global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig _config;
        private global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectData[] _rectDataArray;

        // PORTED_RVA: 0x4c8ae50
        // PORTED_RVA: 0x4c8c80c
        public event global::System.EventHandler<global::System.ValueTuple<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2>> OnCalculateRectsEvent;

        // PORTED_RVA: 0x4c8af00
        public void Init(global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig config)
        {
            _config = config;
            global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectDataRule[] rectRuleList = _config.RectRuleList;
            _rectDataArray = new global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectData[rectRuleList.Length];
            for (int i = 0; i < rectRuleList.Length; i++)
            {
                global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectData data = new global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectData();
                data.ExpandRule = rectRuleList[i].Expand;
                data.FingerRadius = _config.InputOffsetSize;
                data.Padding = _config.Padding;
                _rectDataArray[i] = data;
            }
        }

        // PORTED_RVA: 0x4c8b870
        public global::UnityEngine.Vector2 CalculateTooltip(global::UnityEngine.RectTransform parenCanvasRect, global::UnityEngine.RectTransform toolTipRect, global::UnityEngine.Vector2 inputPosition)
        {
            global::UnityEngine.Rect canvasRect = parenCanvasRect.rect;
            global::UnityEngine.Vector2 pointInRect = GetPointInRect(parenCanvasRect, inputPosition);
            Calculate(parenCanvasRect, pointInRect);
            if (toolTipRect == null)
            {
                return global::UnityEngine.Vector2.zero;
            }

            int[] order = pointInRect.x < canvasRect.width * 0.5f ? _config.OrderOnLeftSide : _config.OrderOnRightSide;
            global::UnityEngine.Vector2 toolTipSize = toolTipRect.rect.size;
            for (int i = 0; i < order.Length; i++)
            {
                int index = order[i];
                global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectData rectData = _rectDataArray[index];
                global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectDataRule rule = _config.RectRuleList[index];
                global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, global::UnityEngine.Rect> canContent = rectData.IsCanContent(toolTipRect.rect);
                if (canContent.IsLeft)
                {
                    continue;
                }

                global::UnityEngine.Rect zoneRect = canContent.AsRight;
                float zoneX;
                switch (rule.zoneAlignRule.tooltipHorizontalAlign)
                {
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipHorizontalAlign.Left:
                        zoneX = zoneRect.x;
                        break;
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipHorizontalAlign.Center:
                        zoneX = zoneRect.x + zoneRect.width * 0.5f;
                        break;
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipHorizontalAlign.Right:
                        zoneX = zoneRect.x + zoneRect.width;
                        break;
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipHorizontalAlign.Target:
                        zoneX = pointInRect.x;
                        break;
                    default:
                        zoneX = 0f;
                        break;
                }

                float zoneY;
                switch (rule.zoneAlignRule.tooltipVerticalAlign)
                {
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipVerticalAlign.Top:
                        zoneY = zoneRect.y + zoneRect.height;
                        break;
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipVerticalAlign.Center:
                        zoneY = zoneRect.y + zoneRect.height * 0.5f;
                        break;
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipVerticalAlign.Bottom:
                        zoneY = zoneRect.y;
                        break;
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipVerticalAlign.Target:
                        zoneY = pointInRect.y;
                        break;
                    default:
                        zoneY = 0f;
                        break;
                }

                float offsetX;
                switch (rule.targetTooltipAlignRule.tooltipHorizontalAlign)
                {
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipHorizontalAlign.Center:
                        offsetX = toolTipSize.x * 0.5f;
                        break;
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipHorizontalAlign.Right:
                        offsetX = toolTipSize.x;
                        break;
                    default:
                        offsetX = 0f;
                        break;
                }

                float offsetY;
                switch (rule.targetTooltipAlignRule.tooltipVerticalAlign)
                {
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipVerticalAlign.Top:
                        offsetY = toolTipSize.y;
                        break;
                    case global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipVerticalAlign.Center:
                        offsetY = toolTipSize.y * 0.5f;
                        break;
                    default:
                        offsetY = 0f;
                        break;
                }

                global::UnityEngine.Vector2 desirePosition = new global::UnityEngine.Vector2(zoneX - offsetX, zoneY - offsetY);
                global::UnityEngine.Vector2 overlap = CalculateOverlaps(desirePosition, zoneRect, toolTipSize);
                return desirePosition + overlap;
            }

            return global::UnityEngine.Vector2.zero;
        }

        // PORTED_RVA: 0x4c8c8c4
        private global::UnityEngine.Vector2 GetPointInRect(global::UnityEngine.RectTransform parentCanvasRect, global::UnityEngine.Vector2 inputPoint)
        {
            global::UnityEngine.Vector2 pivot = parentCanvasRect.pivot;
            global::UnityEngine.Rect rect = parentCanvasRect.rect;
            return new global::UnityEngine.Vector2(inputPoint.x + pivot.x * rect.width, inputPoint.y + pivot.y * rect.height);
        }

        // PORTED_RVA: 0x4c8ccb8
        private global::UnityEngine.Vector2 CalculateOverlaps(global::UnityEngine.Vector2 desirePosition, global::UnityEngine.Rect desireRect, global::UnityEngine.Vector2 toolTipSize)
        {
            float minY = global::UnityEngine.Mathf.Max(desireRect.y - desirePosition.y, 0f);
            float maxY = global::UnityEngine.Mathf.Min(desireRect.y + desireRect.height - (desirePosition.y + toolTipSize.y), 0f);
            float minX = global::UnityEngine.Mathf.Max(desireRect.x - desirePosition.x, 0f);
            float maxX = global::UnityEngine.Mathf.Min(desireRect.x + desireRect.width - (desirePosition.x + toolTipSize.x), 0f);
            return new global::UnityEngine.Vector2(minX + maxX, minY + maxY);
        }

        // PORTED_RVA: 0x4c8c974
        private void Calculate(global::UnityEngine.RectTransform parentCanvasRect, global::UnityEngine.Vector2 calculatedPosition)
        {
            for (int i = 0; i < _config.RectRuleList.Length; i++)
            {
                global::UnityEngine.Rect rect = _rectDataArray[i].CalculateRect(calculatedPosition, parentCanvasRect.rect.size);
                OnCalculateRectsEvent?.Invoke(this, new global::System.ValueTuple<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2>(i, rect.position, rect.size));
            }
        }

        // PORTED_RVA: 0x4c8bf40
        public TooltipRectCalculationController()
        {
        }
    }
}
