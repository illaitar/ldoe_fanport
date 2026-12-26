// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.WeaponTooltipParams
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class WeaponTooltipParams : global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams
    {
        // PORTED_RVA: 0x4c8d6d8
        public string Caption { get; }

        // PORTED_RVA: 0x4c8d6e0
        public string Description { get; }

        // PORTED_RVA: 0x4c8d6e8
        public global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color>> Mods { get; }

        // PORTED_RVA: 0x4c8d6f0
        public bool ShowPerkSeparator { get; }

        // PORTED_RVA: 0x4c8d6f8
        public global::System.ValueTuple<global::UnityEngine.Sprite, string> Perk { get; }

        // PORTED_RVA: 0x4c8d704
        public string Stats { get; }

        // PORTED_RVA: 0x4c8d70c
        public bool IsExpiring => ExpiringTs > 0.0;

        // PORTED_RVA: 0x4c8d71c
        public string ExpiringText { get; }

        // PORTED_RVA: 0x4c8d724
        public double ExpiringTs { get; }

        // PORTED_RVA: 0x4c8d72c
        public global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipConfig TooltipConfig { get; }

        // PORTED_RVA: 0x4c8d734
        public global::UnityEngine.Vector2 Position { get; }

        // PORTED_RVA: 0x4c8d73c
        global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType global::Assets.Core.Game.Battle.Gui.Tooltips.ITooltipParams.Type => global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType.Weapon;

        // PORTED_RVA: 0x4c8d744
        public bool NeedMoveWhenOverlap => true;

        // PORTED_RVA: 0x4c8d608
        public WeaponTooltipParams(string caption, string description, global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color>> mods, bool showPerkSeparator, global::System.ValueTuple<global::UnityEngine.Sprite, string> perk, string stats, string expiringText, double expiringTs)
        {
            Caption = caption;
            Description = description;
            Mods = mods;
            ShowPerkSeparator = showPerkSeparator;
            Perk = perk;
            Stats = stats;
            ExpiringText = expiringText;
            ExpiringTs = expiringTs;
        }
    }
}
