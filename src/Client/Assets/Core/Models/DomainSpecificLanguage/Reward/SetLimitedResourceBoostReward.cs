// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetLimitedResourceBoostReward
using System;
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
    public class SetLimitedResourceBoostReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resourceCollection;
        private readonly string _resource;
        private readonly IAmount _boost;

        public string ResourceId
        {
            // PORTED_RVA: 0x47253cc
            get => _resource;
        }

        // PORTED_RVA: 0x47253d4
        public SetLimitedResourceBoostReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resourceCollection = descrNode.GetString("resource_collection", "resources");
            _resource = descrNode.GetString("resource", string.Empty);
            _boost = BuildDescription<IAmount>(descrNode.GetValue("boost", 0));
        }

        // PORTED_RVA: 0x47255b0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LimitedResource resource = entity.Get<IResourceCollection>(_resourceCollection).Get<LimitedResource>(_resource);
            double boost = _boost.Generate(entity, arguments);
            resource.BoostAmount = boost;
            resource.SetAmount(Math.Min(resource.GetAmount(), resource.Maximum));
            return new StaticResourceRewardResult(Type, _resource, boost);
        }

        // PORTED_RVA: 0x4725878
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return _boost.Generate(entity, arguments);
        }
    }
}
