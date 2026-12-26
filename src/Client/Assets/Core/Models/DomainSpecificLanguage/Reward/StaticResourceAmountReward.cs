// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StaticResourceAmountReward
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
    public class StaticResourceAmountReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resource;
        private readonly IAmount _amount;

        public string ResourceId
        {
            // PORTED_RVA: 0x47304e8
            get => _resource;
        }

        public IAmount Amount
        {
            // PORTED_RVA: 0x47304f0
            get => _amount;
        }

        // PORTED_RVA: 0x47304f8
        public StaticResourceAmountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", string.Empty);
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x4730680
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IResourceCollection>("resources")[_resource].AddAmount(_amount.Generate(entity, arguments));
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4730920
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return _amount.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x47309d8
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(_resource))
            {
                logFunc(this, "resource field is empty");
                return false;
            }

            return ReferencesDebugger.CheckFunction("resource", new object[] { references, logFunc, this, _resource, args });
        }
    }
}
