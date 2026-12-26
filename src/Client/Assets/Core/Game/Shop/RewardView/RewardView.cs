// PORTED_CLASS: Assets.Core.Game.Shop.RewardView.RewardView
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Shop.RewardView
{
    public abstract class RewardView : IRewardView, ITyped
    {
        // PORTED_RVA: 0x48bef30
        public string Type { get; }

        // PORTED_RVA: 0x48be938
        protected RewardView(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", string.Empty);
        }

        public abstract SingleRewardInfo GetSingleRewardInfo(Player player);

        // PORTED_RVA: 0x681e8c0
        protected T BuildTypedDescription<T>(IDictionary<string, object> node)
        {
            string type = node.GetString("type", string.Empty);
            return FactoryManager.Factory.Build<T>(type, node);
        }

        // PORTED_RVA: 0x681e84c
        protected T BuildTypedDescription<T>(params object[] param)
        {
            return FactoryManager.Factory.Build<T>(param);
        }
    }
}
