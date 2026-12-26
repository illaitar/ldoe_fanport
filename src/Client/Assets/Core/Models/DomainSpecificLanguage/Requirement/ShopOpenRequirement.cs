// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ShopOpenRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class ShopOpenRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x47778d8
        public ShopOpenRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x477793c
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Manager.ModelViews.PreinitializedDialogsModelView dialogs = entity.Context.ModelView.DialogsModel.PreinitializedDialogsModelView;
            if (!dialogs.ContainsDialog("shop"))
            {
                return false;
            }
            return dialogs.GetDialog<global::Assets.Core.Game.Shop.ShopDialogController>("shop").IsShow;
        }
    }
}
