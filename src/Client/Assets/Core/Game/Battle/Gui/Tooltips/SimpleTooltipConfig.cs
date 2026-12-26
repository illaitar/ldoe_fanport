// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.SimpleTooltipConfig
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class SimpleTooltipConfig : global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig
    {
        // PORTED_RVA: 0x4c8bf48
        public global::UnityEngine.Vector2 InputOffsetSize { get; }

        // PORTED_RVA: 0x4c8bf50
        public global::UnityEngine.Vector2 Padding { get; }

        // PORTED_RVA: 0x4c8bf58
        public global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectDataRule[] RectRuleList { get; }

        // PORTED_RVA: 0x4c8bf60
        public int[] OrderOnLeftSide { get; }

        // PORTED_RVA: 0x4c8bf68
        public int[] OrderOnRightSide { get; }

        // PORTED_RVA: 0x4c8bf70
        public SimpleTooltipConfig(global::UnityEngine.Vector2 inputOffsetSize, global::UnityEngine.Vector2 padding, global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectDataRule[] rectRuleList, int[] orderOnLeftSide, int[] orderOnRightSide)
        {
            InputOffsetSize = inputOffsetSize;
            Padding = padding;
            RectRuleList = rectRuleList;
            OrderOnLeftSide = orderOnLeftSide;
            OrderOnRightSide = orderOnRightSide;
        }
    }
}
