// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetLimitedResourceBoostDecreaseReward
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
    public class SetLimitedResourceBoostDecreaseReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resourceCollection;
        private readonly string _resource;
        private readonly IAmount _decrease;

        public string ResourceId
        {
            // PORTED_RVA: 0x4724e64
            get => _resource;
        }

        // PORTED_RVA: 0x4724e6c
        public SetLimitedResourceBoostDecreaseReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resourceCollection = descrNode.GetString("resource_collection", "resources");
            _resource = descrNode.GetString("resource", string.Empty);
            _decrease = BuildDescription<IAmount>(descrNode.GetValue("decrease", 0));
        }

        // PORTED_RVA: 0x4725048
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LimitedResource resource = entity.Get<IResourceCollection>(_resourceCollection).Get<LimitedResource>(_resource);
            double amount = _decrease.Generate(entity, arguments);
            resource.DecreaseAmount = amount;
            return new StaticResourceRewardResult(Type, _resource, amount);
        }

        // PORTED_RVA: 0x4725314
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return _decrease.Generate(entity, arguments);
        }
    }
}
