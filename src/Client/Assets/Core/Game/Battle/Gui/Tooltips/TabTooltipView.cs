// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.TabTooltipView
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class TabTooltipView : global::Assets.Core.Game.Battle.Gui.Tooltips.BaseTooltipView<global::Assets.Core.Game.Battle.Gui.Tooltips.TabTooltipParams>
    {
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _textLabel;

        // PORTED_RVA: 0x4c8c770
        protected override void InnerShow(global::Assets.Core.Game.Battle.Gui.Tooltips.TabTooltipParams tooltipParams)
        {
            _textLabel.text = tooltipParams.Description;
        }

        // PORTED_RVA: 0x4c8c794
        public TabTooltipView()
        {
        }
    }
}
