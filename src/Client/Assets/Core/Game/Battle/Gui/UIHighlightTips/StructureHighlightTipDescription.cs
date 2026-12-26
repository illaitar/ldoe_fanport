// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightTipDescription
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class StructureHighlightTipDescription : global::Assets.Core.Models.Description.TypedDescription
    {
        // PORTED_RVA: 0x4c876ec
        public global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightType HighlightType { get; }

        // PORTED_RVA: 0x4c876f4
        public StructureHighlightTipDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            HighlightType = (global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightType)global::Extensions.RawNodeExtension.GetInt(descrNode, "highlight_type");
        }

        // PORTED_RVA: 0x4c87780
        public StructureHighlightTipDescription(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightType highlightType)
            : base(string.Empty, new global::System.Collections.Generic.Dictionary<string, object> { { "type", "structure_highlight" } })
        {
            HighlightType = highlightType;
        }
    }
}
