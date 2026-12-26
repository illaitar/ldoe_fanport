// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectData
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class TooltipRectData
    {
        public global::Assets.Core.Game.Battle.Gui.Tooltips.RectExpand ExpandRule;
        public global::UnityEngine.Vector2 FingerRadius;
        public global::UnityEngine.Vector2 Padding;
        private global::UnityEngine.Rect _rect;

        // PORTED_RVA: 0x4c8cd80
        public global::UnityEngine.Rect CalculateRect(global::UnityEngine.Vector2 point, global::UnityEngine.Vector2 canvasRectSize)
        {
            _rect = Calculate(point, canvasRectSize);
            return _rect;
        }

        // PORTED_RVA: 0x4c8ce30
        private global::UnityEngine.Rect Calculate(global::UnityEngine.Vector2 point, global::UnityEngine.Vector2 canvasRectSize)
        {
            switch (ExpandRule)
            {
                case global::Assets.Core.Game.Battle.Gui.Tooltips.RectExpand.Right:
                {
                    float x = point.x + FingerRadius.x;
                    float y = Padding.y;
                    float width = canvasRectSize.x - x - Padding.x;
                    float height = canvasRectSize.y - y - Padding.y;
                    return new global::UnityEngine.Rect(x, y, width, height);
                }
                case global::Assets.Core.Game.Battle.Gui.Tooltips.RectExpand.Left:
                {
                    float x = Padding.x;
                    float y = Padding.y;
                    float width = point.x - FingerRadius.x - x;
                    float height = canvasRectSize.y - y - Padding.y;
                    return new global::UnityEngine.Rect(x, y, width, height);
                }
                case global::Assets.Core.Game.Battle.Gui.Tooltips.RectExpand.Both:
                {
                    float x = Padding.x;
                    float y = point.y + FingerRadius.y;
                    float width = canvasRectSize.x - (x + x);
                    float height = canvasRectSize.y - y - Padding.y;
                    return new global::UnityEngine.Rect(x, y, width, height);
                }
                default:
                    return global::UnityEngine.Rect.zero;
            }
        }

        // PORTED_RVA: 0x4c8cb7c
        public global::Framework.Legacy.Core.Either.IEither<global::Models.Unit.Unit, global::UnityEngine.Rect> IsCanContent(global::UnityEngine.Rect desireSize)
        {
            if (desireSize.width <= _rect.width && desireSize.height <= _rect.height)
            {
                return new global::Framework.Legacy.Core.Either.Right<global::Models.Unit.Unit, global::UnityEngine.Rect>(_rect);
            }

            return new global::Framework.Legacy.Core.Either.Left<global::Models.Unit.Unit, global::UnityEngine.Rect>(global::Models.Unit.Unit.unit);
        }

        // PORTED_RVA: 0x4c8c8bc
        public TooltipRectData()
        {
        }
    }
}
