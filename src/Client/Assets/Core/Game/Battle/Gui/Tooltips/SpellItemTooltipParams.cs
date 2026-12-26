// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.SpellItemTooltipParams
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class SpellItemTooltipParams : global::Assets.Core.Game.Battle.Gui.Tooltips.SyncTooltipParams
    {
        // PORTED_RVA: 0x4c8c0d8
        public global::UnityEngine.Sprite SpellIcon { get; }

        // PORTED_RVA: 0x4c8c0e0
        public string SpellHeader { get; }

        // PORTED_RVA: 0x4c8c0e8
        public string SpellDescription { get; }

        // PORTED_RVA: 0x4c8bff8
        public SpellItemTooltipParams(string caption, string text, string stats, string gearScore, global::UnityEngine.Sprite spellIcon, string spellHeader, string spellDescription, bool showGs)
            : base(caption, text, stats, gearScore, string.Empty, false, showGs)
        {
            SpellIcon = spellIcon;
            SpellHeader = spellHeader;
            SpellDescription = spellDescription;
        }

        // PORTED_RVA: 0x4c8c0d0
        protected override global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType Type()
        {
            return global::Assets.Core.Game.Battle.Gui.Tooltips.TooltipParamsType.SpellItem;
        }
    }
}
