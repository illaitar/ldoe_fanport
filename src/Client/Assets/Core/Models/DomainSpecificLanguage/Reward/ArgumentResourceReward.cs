// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ArgumentResourceReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ArgumentResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _key;
        private readonly DoublePrivate _amount;

        // PORTED_RVA: 0x46d562c
        public string ResourceId => _key;

        // PORTED_RVA: 0x46d5634
        public ArgumentResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", "");
            _amount = new DoublePrivate(descrNode.GetDouble("amount"));
        }

        // PORTED_RVA: 0x46d573c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IResourceCollection resources = entity.Get<IResourceCollection>("resources");
            string resourceId = arguments.GetString(_key, "");
            resources[resourceId].AddAmount(_amount.GetValue());
            return new StaticResourceRewardResult(Type, _key, _amount.GetValue());
        }

        // PORTED_RVA: 0x46d5a24
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return _amount.GetValue();
        }
    }
}
