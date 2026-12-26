// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class UIHighlightTipModel : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipModel
    {
        private bool _completed;

        // PORTED_RVA: 0x4c88894
        public global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IUIHighlightTipDescription TipDescription { get; }

        // PORTED_RVA: 0x4c8889c
        public bool IsComplete => _completed;

        // PORTED_RVA: 0x4c888a4
        public UIHighlightTipModel()
        {
            TipDescription = global::Assets.Core.Game.Battle.Gui.UIHighlightTips.EmptyUIHighlightTipDescription.Instance;
        }

        // PORTED_RVA: 0x4c868fc
        public UIHighlightTipModel(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IUIHighlightTipDescription tipDescription)
        {
            TipDescription = tipDescription;
        }

        // PORTED_RVA: 0x4c88944
        public void Update(float deltaTime)
        {
        }

        // PORTED_RVA: 0x4c88948
        public void Complete()
        {
            _completed = true;
        }
    }
}
