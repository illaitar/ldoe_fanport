// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipDescription
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class UIHighlightTipDescription : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipDescriptionBase
    {
        public bool UseUIStorage;
        public global::UnityEngine.GameObject CustomContainer;

        // PORTED_RVA: 0x4c883ec
        public string UIElementId { get; }

        // PORTED_RVA: 0x4c883f4
        public global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightType HighlightType { get; }

        // PORTED_RVA: 0x4c883fc
        public UIHighlightTipDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            UIElementId = global::Extensions.RawNodeExtension.GetString(descrNode, "ui_id", string.Empty);
            HighlightType = (global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightType)global::Extensions.RawNodeExtension.GetInt(descrNode, "highlight_type");
            UseUIStorage = true;
        }

        // PORTED_RVA: 0x4c88570
        public UIHighlightTipDescription(string uiElementId, global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightType highlightType)
            : base(new global::System.Collections.Generic.Dictionary<string, object> { { "type", "ui_highlight" } })
        {
            UIElementId = uiElementId;
            HighlightType = highlightType;
            UseUIStorage = true;
        }

        // PORTED_RVA: 0x4c88670
        public UIHighlightTipDescription(global::UnityEngine.GameObject uiElement, global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightType highlightType)
            : base(new global::System.Collections.Generic.Dictionary<string, object> { { "type", "ui_highlight" } })
        {
            CustomContainer = uiElement;
            HighlightType = highlightType;
            UseUIStorage = false;
        }
    }
}
