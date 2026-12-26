// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearCounterStaticResourceReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearCounterStaticResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resource;

        // PORTED_RVA: 0x46d9d50
        public string ResourceId => _resource;

        // PORTED_RVA: 0x46d9d58
        public ClearCounterStaticResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x46d9de8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<ResourceCollection>("resources")[_resource].SetAmount(0.0);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46d9f94
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return 0.0;
        }
    }
}
