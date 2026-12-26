// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipModel
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class StructureHighlightTipModel : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipModel
    {
        // PORTED_RVA: 0x4c87878
        // PORTED_RVA: 0x4c87880
        public bool IsComplete { get; private set; }

        // PORTED_RVA: 0x4c87888
        public global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipDescription Description { get; }

        // PORTED_RVA: 0x4c87890
        public StructureHighlightTipModel(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipDescription tipDescription)
        {
            Description = tipDescription;
        }

        // PORTED_RVA: 0x4c878c0
        public void Complete()
        {
            IsComplete = true;
        }
    }
}
