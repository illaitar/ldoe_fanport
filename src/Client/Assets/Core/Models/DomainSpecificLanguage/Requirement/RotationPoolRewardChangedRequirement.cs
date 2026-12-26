// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RotationPoolRewardChangedRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class RotationPoolRewardChangedRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x477717c
        // PORTED_RVA: 0x4777184
        public string RotationPoolPackId { get; private set; }

        // PORTED_RVA: 0x477718c
        public RotationPoolRewardChangedRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            RotationPoolPackId = global::Extensions.RawNodeExtension.GetString(descrNode, "pack_id", string.Empty);
        }

        // PORTED_RVA: 0x477723c
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (string.IsNullOrEmpty(RotationPoolPackId))
            {
                return false;
            }

            global::Assets.Core.Models.Shop.Model.PoolShopPackModel packModel = entity.Context.Player.ShopModel.GetPackModel<global::Assets.Core.Models.Shop.Model.PoolShopPackModel>(RotationPoolPackId);
            if (packModel == null)
            {
                return false;
            }

            bool isChangedRfm = packModel.IsChangedRfm;
            packModel.IsChangedRfm = false;
            return isChangedRfm;
        }
    }
}
