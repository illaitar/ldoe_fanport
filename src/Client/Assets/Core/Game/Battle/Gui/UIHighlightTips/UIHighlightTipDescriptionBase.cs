// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipDescriptionBase
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public abstract class UIHighlightTipDescriptionBase : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IUIHighlightTipDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x4c8876c
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement Requirement { get; }

        // PORTED_RVA: 0x4c884c8
        protected UIHighlightTipDescriptionBase(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Requirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "requirement"));
        }

        // PORTED_RVA: 0x4c88774
        public virtual bool Check(global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Arguments.IArguments args)
        {
            return Requirement.Check(player, args);
        }

        // PORTED_RVA: 0x4c8882c
        public virtual global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel BuildModel(global::Assets.Core.Models.Entity.EntityContext entityContext)
        {
            return new global::Assets.Core.Game.Battle.Gui.UIHighlightTips.UIHighlightTipModel(this);
        }
    }
}
