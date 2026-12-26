// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.EmptyUIHighlightTipDescription
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class EmptyUIHighlightTipDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IUIHighlightTipDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x4c86730
        public static global::Assets.Core.Game.Battle.Gui.UIHighlightTips.EmptyUIHighlightTipDescription Instance { get; } = new global::Assets.Core.Game.Battle.Gui.UIHighlightTips.EmptyUIHighlightTipDescription();

        // PORTED_RVA: 0x4c86788
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement Requirement => global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement.True;

        // PORTED_RVA: 0x4c867d8
        private EmptyUIHighlightTipDescription()
            : base(string.Empty, global::Extensions.EmptyRaw.Default)
        {
        }

        // PORTED_RVA: 0x4c8688c
        public bool Check(global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Arguments.IArguments args)
        {
            return true;
        }

        // PORTED_RVA: 0x4c86894
        public global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel BuildModel(global::Assets.Core.Models.Entity.EntityContext entityContext)
        {
            return new global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel(this);
        }
    }
}
