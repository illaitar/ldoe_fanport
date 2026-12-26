// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PackLastBonusRequirement
using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.Model;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PackLastBonusRequirement : Requirement
    {
        private readonly string _packId;

        // PORTED_RVA: 0x476c878
        public PackLastBonusRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _packId = descrNode.GetString("pack_id", "");
        }

        // PORTED_RVA: 0x476c928
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IShopPackModel packModel = entity.Context.Player.ShopModel.GetPackModel<IShopPackModel>(_packId);
            if (packModel?.Description is ShopPackViewDescription description && description.Bonuses != null && description.Bonuses.HasLastBonus)
            {
                double endTs = description.Bonuses.EndTs != null ? description.Bonuses.EndTs.Generate(entity, arguments) : packModel.MainLimitModel.EndTs;
                if (endTs > 0.0)
                {
                    double now = entity.Context.TsNow.Now;
                    return now >= endTs - description.Bonuses.LastBonusDurationTs && now < endTs;
                }
            }
            return false;
        }
    }
}
