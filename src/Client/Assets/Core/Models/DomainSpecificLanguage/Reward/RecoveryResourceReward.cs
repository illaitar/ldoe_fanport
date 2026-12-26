// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RecoveryResourceReward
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
    public class RecoveryResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resource;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x4710974
        public string ResourceId => _resource;

        // PORTED_RVA: 0x471097c
        public RecoveryResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x4710b00
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            RecoveryResource resource = entity.Get<IResourceCollection>("resources").Get<RecoveryResource>(_resource);
            double current = resource.GetAmount();
            double add = _amount.Generate(entity, arguments);
            double max = resource.Maximum;
            double next = current + add <= max ? current + add : max;
            resource.SetAmount(next);
            return new StaticResourceRewardResult(Type, _resource, next);
        }

        // PORTED_RVA: 0x4710da4
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return _amount.Generate(entity, arguments);
        }
    }
}
