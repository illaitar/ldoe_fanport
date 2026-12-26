// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LimitedResourceBoostDecreaseReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LimitedResourceBoostDecreaseReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resourceCollection;
        private readonly string _resource;
        private readonly IAmount _decrease;

        // PORTED_RVA: 0x46fd5d4
        public string ResourceId => _resource;

        // PORTED_RVA: 0x46fd5dc
        public LimitedResourceBoostDecreaseReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resourceCollection = descrNode.GetString("resource_collection", "resources");
            _resource = descrNode.GetString("resource", string.Empty);
            _decrease = BuildDescription<IAmount>(descrNode.GetValue("decrease", 0));
        }

        // PORTED_RVA: 0x46fd7b4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LimitedResource resource = entity.Get<IResourceCollection>(_resourceCollection).Get<LimitedResource>(_resource);
            double decrease = _decrease.Generate(entity, arguments);
            resource.DecreaseAmount += decrease;
            return new StaticResourceRewardResult(Type, _resource, decrease);
        }

        // PORTED_RVA: 0x46fda0c
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return _decrease.Generate(entity, arguments);
        }
    }
}
