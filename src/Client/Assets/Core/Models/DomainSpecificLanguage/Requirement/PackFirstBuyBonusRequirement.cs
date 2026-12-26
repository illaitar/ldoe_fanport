// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PackFirstBuyBonusRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.Model;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PackFirstBuyBonusRequirement : Requirement
    {
        private readonly string _packId;
        private readonly int _max;

        // PORTED_RVA: 0x476c630
        public PackFirstBuyBonusRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _packId = descrNode.GetString("pack_id", "");
            _max = descrNode.GetInt("max", 1);
        }

        // PORTED_RVA: 0x476c710
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IShopPackModel packModel = entity.Context.Player.ShopModel.GetPackModel<IShopPackModel>(_packId);
            if (packModel == null)
            {
                return false;
            }
            return packModel.MainLimitModel.CurrentPurchaseQuantity < _max;
        }
    }
}
