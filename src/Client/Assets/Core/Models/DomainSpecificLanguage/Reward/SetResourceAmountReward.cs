// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetResourceAmountReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetResourceAmountReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward, IResourceReward, IReward, ITyped
    {
        // PORTED_RVA: 0x4726390
        public string ResourceId { get; }

        // PORTED_RVA: 0x4726398
        public IAmount Amount { get; }

        // PORTED_RVA: 0x47263a0
        public SetResourceAmountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ResourceId = descrNode.GetString("resource", string.Empty);
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x4726528
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IResource resource = entity.Get<IResourceCollection>("resources")[ResourceId];
            double amount = Amount.Generate(entity, arguments);
            resource.SetAmount(amount);
            return new StaticResourceRewardResult(Type, ResourceId, amount);
        }

        // PORTED_RVA: 0x47267c8
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(ResourceId))
            {
                logFunc(this, "resource field is empty");
                return false;
            }

            return ReferencesDebugger.CheckFunction("resource", new object[] { references, logFunc, this, ResourceId, args });
        }

        // PORTED_RVA: 0x47269dc
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return Amount.Generate(entity, arguments);
        }
    }
}
