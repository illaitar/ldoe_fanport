// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.TraderReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Trader;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class TraderReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _trader;
        private readonly string _traderName;

        // PORTED_RVA: 0x4733ac0
        public TraderReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _trader = descrNode.GetString("trader", string.Empty);
            _traderName = descrNode.GetString("trader_name", "common");
        }

        // PORTED_RVA: 0x4733ba4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ITraderDescription description = entity.Context.References.Traders[_trader];
            entity.Context.Player.PlayerTraderModels.SetTrader(_traderName, description, entity, arguments);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4733d50
        protected override void ValidateOnBuild(IDictionary<string, object> descrNode)
        {
            descrNode.ContainsKey("trader_name");
        }

        // PORTED_RVA: 0x4733e0c
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(_traderName))
            {
                logFunc(this, "trader_name is empty");
                return false;
            }

            return true;
        }
    }
}
