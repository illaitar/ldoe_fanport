// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.TabTooltipParams
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class TabTooltipParams : global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams
    {
        // PORTED_RVA: 0x4c8c724
        public string Description { get; }

        // PORTED_RVA: 0x4c8c72c
        public bool NeedMoveWhenOverlap { get; }

        // PORTED_RVA: 0x4c8c734
        public bool IsExpiring { get; }

        // PORTED_RVA: 0x4c8c73c
        public string ExpiringText { get; }

        // PORTED_RVA: 0x4c8c744
        public double ExpiringTs { get; }

        // PORTED_RVA: 0x4c8c74c
        public global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig TooltipConfig { get; }

        // PORTED_RVA: 0x4c8c754
        public global::UnityEngine.Vector2 Position { get; }

        // PORTED_RVA: 0x4c8c764
        global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams.Type => Type();

        // PORTED_RVA: 0x4c8c6cc
        public TabTooltipParams(string description, global::UnityEngine.Vector2 position, global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig config)
        {
            Description = description;
            TooltipConfig = config;
            Position = position;
        }

        // PORTED_RVA: 0x4c8c75c
        protected virtual global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType Type()
        {
            return global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType.Tab;
        }
    }
}
