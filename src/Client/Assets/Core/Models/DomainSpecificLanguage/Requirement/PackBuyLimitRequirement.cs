// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PackBuyLimitRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.Model;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PackBuyLimitRequirement : Requirement
    {
        private readonly string _packId;
        private readonly bool _isSale;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x476c190
        public string PackId => _packId;

        // PORTED_RVA: 0x476c198
        public PackBuyLimitRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _packId = descrNode.GetString("pack_id", "");
            _isSale = descrNode.GetBool("is_sale", false);
            _amount = descrNode.ContainsKey("amount") ? BuildTyped<IAmount>(descrNode.GetNode("amount")) : null;
        }

        // PORTED_RVA: 0x476c384
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IPurchasedShopPackModel packModel = GetShopPackModel(entity);
            ResetShopPackActiveModel limitModel = _isSale ? packModel.SaleLimitModel : packModel.MainLimitModel;
            if (limitModel.IsUnlimited)
            {
                return true;
            }
            double amount = _amount?.Generate(entity, arguments) ?? 1.0;
            return limitModel.CurrentPurchaseQuantity + amount <= limitModel.MaximumPurchaseQuantity;
        }

        // PORTED_RVA: 0x476c558
        private IPurchasedShopPackModel GetShopPackModel(IEntity entity)
        {
            return entity.Context.Player.ShopModel.GetPackModel<IPurchasedShopPackModel>(_packId);
        }
    }
}
