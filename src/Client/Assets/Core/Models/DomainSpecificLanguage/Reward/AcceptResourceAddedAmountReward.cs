// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AcceptResourceAddedAmountReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AcceptResourceAddedAmountReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resource;

        // PORTED_RVA: 0x46cfb58
        public string ResourceId => _resource;

        // PORTED_RVA: 0x46cfb60
        public AcceptResourceAddedAmountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x46cfbf0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IResource resource = entity.Get<IResourceCollection>("resources")[_resource];
            double addedAmount = resource.AddedAmount;
            resource.AcceptAddedAmount();
            return new StaticResourceRewardResult(Type, _resource, addedAmount);
        }

        // PORTED_RVA: 0x46cfe6c
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return 0.0;
        }
    }
}
