// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.TooltipConfig
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    [global::UnityEngine.CreateAssetMenuAttribute(fileName = "TooltipConfig", menuName = "Config/TooltipConfig", order = 0)]
    public class TooltipConfig : global::UnityEngine.ScriptableObject, global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector2 _inputOffsetSize;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Vector2 _padding;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectDataRule[] _rectRuleList;
        [global::UnityEngine.SerializeField]
        private int[] _orderOnLeftSide;
        [global::UnityEngine.SerializeField]
        private int[] _orderOnRightSide;

        // PORTED_RVA: 0x4c8c7dc
        public global::UnityEngine.Vector2 InputOffsetSize => _inputOffsetSize;

        // PORTED_RVA: 0x4c8c7e4
        public global::UnityEngine.Vector2 Padding => _padding;

        // PORTED_RVA: 0x4c8c7ec
        public global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipRectDataRule[] RectRuleList => _rectRuleList;

        // PORTED_RVA: 0x4c8c7f4
        public int[] OrderOnLeftSide => _orderOnLeftSide;

        // PORTED_RVA: 0x4c8c7fc
        public int[] OrderOnRightSide => _orderOnRightSide;

        // PORTED_RVA: 0x4c8c804
        public TooltipConfig()
        {
        }
    }
}
