// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearTraderReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Trader;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearTraderReward : Reward
    {
        private readonly string _traderName;

        // PORTED_RVA: 0x46db0f4
        public ClearTraderReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _traderName = descrNode.GetString("trader_name", "common");
        }

        // PORTED_RVA: 0x46db184
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            PlayerTraderModels traders = entity.Get<PlayerTraderModels>("traders");
            if (traders.HasTrader(_traderName))
            {
                IPlayerTraderModel trader = traders.GetTrader(_traderName);
                if (trader.CheckTraderInfo())
                {
                    trader.ClearTrader();
                }
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46db3a4
        protected override void ValidateOnBuild(IDictionary<string, object> descrNode)
        {
            descrNode.ContainsKey("trader_name");
        }

        // PORTED_RVA: 0x46db460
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
