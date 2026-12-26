// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PackTsLimitRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.Model;
using Assets.Core.Models.Shop.Model.Enums;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PackTsLimitRequirement : Requirement
    {
        private readonly string _packId;
        private readonly PackType? _limitType;

        // PORTED_RVA: 0x476ccd4
        public PackTsLimitRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _packId = descrNode.GetString("pack_id", "");
            _limitType = descrNode.GetEnum<PackType>("limit_type", null);
        }

        // PORTED_RVA: 0x476cdd0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GetShopPackModel(entity).GetOrGenerateEndTsStatus(_limitType.Value).Item1;
        }

        // PORTED_RVA: 0x476cea0
        private IShopPackModel GetShopPackModel(IEntity entity)
        {
            return entity.Context.Player.ShopModel.GetPackModel<IShopPackModel>(_packId);
        }
    }
}
