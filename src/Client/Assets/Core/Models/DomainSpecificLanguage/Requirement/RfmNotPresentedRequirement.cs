// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RfmNotPresentedRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class RfmNotPresentedRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _packId;

        // PORTED_RVA: 0x4776654
        public RfmNotPresentedRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _packId = global::Extensions.RawNodeExtension.GetString(descrNode, "pack_id", string.Empty);
        }

        // PORTED_RVA: 0x4776704
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Shop.Model.IShopPackModel packModel = entity.Context.Player.ShopModel.GetPackModel<global::Assets.Core.Models.Shop.Model.IShopPackModel>(_packId);
            return packModel == null || packModel.RfmLimitModel.State == global::Assets.Core.Models.Shop.Model.ShopPackState.Inactive;
        }
    }
}
