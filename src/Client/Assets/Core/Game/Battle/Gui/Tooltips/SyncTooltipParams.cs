// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class SyncTooltipParams : global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams
    {
        // PORTED_RVA: 0x4c8c634
        public string Caption { get; }

        // PORTED_RVA: 0x4c8c63c
        public global::System.Nullable<global::UnityEngine.Color> CaptionColor { get; }

        // PORTED_RVA: 0x4c8c650
        public string Description { get; }

        // PORTED_RVA: 0x4c8c658
        public string Stats { get; }

        // PORTED_RVA: 0x4c8c660
        public string GearScore { get; }

        // PORTED_RVA: 0x4c8c668
        public bool ShowGearScore { get; }

        // PORTED_RVA: 0x4c8c670
        public string AdditionalText { get; }

        // PORTED_RVA: 0x4c8c678
        public bool ShowSeparator { get; }

        // PORTED_RVA: 0x4c8c680
        public bool NeedMoveWhenOverlap { get; }

        // PORTED_RVA: 0x4c8c688
        public bool IsExpiring => ExpiringTs > 0.0;

        // PORTED_RVA: 0x4c8c698
        public string ExpiringText { get; }

        // PORTED_RVA: 0x4c8c6a0
        public double ExpiringTs { get; }

        // PORTED_RVA: 0x4c8c6a8
        public global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig TooltipConfig { get; }

        // PORTED_RVA: 0x4c8c6b0
        public global::UnityEngine.Vector2 Position { get; }

        // PORTED_RVA: 0x4c8c6c0
        global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams.Type => Type();

        // PORTED_RVA: 0x4c8c090
        public SyncTooltipParams(string caption, string description, string stats, string gearScore, string itemSetDescription, bool showSeparator, bool showGs)
            : this(caption, description, stats, itemSetDescription, showSeparator)
        {
            GearScore = gearScore;
            ShowGearScore = showGs;
        }

        // PORTED_RVA: 0x4c8c390
        public SyncTooltipParams(string caption, string description, string stats, string additionalText, bool showSeparator)
            : this(caption, description, true)
        {
            Stats = stats;
            AdditionalText = additionalText;
            ShowSeparator = showSeparator;
        }

        // PORTED_RVA: 0x4c8c440
        public SyncTooltipParams(string caption, string description, string additionalText, bool showSeparator)
            : this(caption, description, true)
        {
            AdditionalText = additionalText;
            ShowSeparator = showSeparator;
        }

        // PORTED_RVA: 0x4c8c47c
        public SyncTooltipParams(string caption, string description, bool needMoveWhenOverlap, string additionalText, bool showSeparator)
            : this(caption, description, needMoveWhenOverlap)
        {
            AdditionalText = additionalText;
            ShowSeparator = showSeparator;
        }

        // PORTED_RVA: 0x4c8c4b4
        public SyncTooltipParams(string caption, string description, global::UnityEngine.Color captionColor)
            : this(caption, description, true)
        {
            CaptionColor = captionColor;
        }

        // PORTED_RVA: 0x4c8c574
        public SyncTooltipParams(string caption, string description, string expiringText, double expiringTs, bool showSeparator)
            : this(caption, description, true)
        {
            ExpiringText = expiringText;
            ExpiringTs = expiringTs;
            ShowSeparator = showSeparator;
        }

        // PORTED_RVA: 0x4c8c3e8
        public SyncTooltipParams(string caption, string description, bool needMoveWhenOverlap = true)
        {
            Caption = caption;
            Description = description;
            NeedMoveWhenOverlap = needMoveWhenOverlap;
        }

        // PORTED_RVA: 0x4c8c5c0
        public SyncTooltipParams(string caption, string description, global::UnityEngine.Vector2 position, global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig config)
        {
            Caption = caption;
            Description = description;
            TooltipConfig = config;
            Position = position;
        }

        // PORTED_RVA: 0x4c8c6b8
        protected virtual global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType Type()
        {
            return global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType.Sync;
        }
    }
}
