// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ResetShopPackLimitsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.Model;
using Assets.Core.Models.Shop.Model.Enums;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ResetShopPackLimitsReward : Reward
    {
        private readonly string _packId;
        private readonly PackType? _limitType;
        private readonly bool _resetState;

        // PORTED_RVA: 0x4719408
        public ResetShopPackLimitsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _packId = descrNode.GetString("pack_id", "");
            _limitType = descrNode.GetEnum<PackType>("limit_type");
            _resetState = descrNode.GetBool("reset_state", false);
        }

        // PORTED_RVA: 0x4719518
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IShopPackModel packModel = entity.Context.Player.ShopModel.GetPackModel<IShopPackModel>(_packId);
            if (packModel != null && _limitType.HasValue)
            {
                packModel.ResetPack(_limitType.Value, _resetState);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
