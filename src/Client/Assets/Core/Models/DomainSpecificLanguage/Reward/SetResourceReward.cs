// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetResourceReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetResourceReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resource;
        private readonly DoublePrivate _amount;

        public string ResourceId
        {
            // PORTED_RVA: 0x4726a94
            get => _resource;
        }

        // PORTED_RVA: 0x4726a9c
        public SetResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", string.Empty);
            _amount = new DoublePrivate(descrNode.GetDouble("amount", 0.0));
        }

        // PORTED_RVA: 0x4726ba4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IResource resource = entity.Get<IResourceCollection>("resources")[_resource];
            resource.SetAmount(_amount.GetValue());
            return new StaticResourceRewardResult(Type, _resource, _amount.GetValue());
        }

        // PORTED_RVA: 0x4726dec
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(_resource))
            {
                logFunc(this, "resource field is empty");
                return false;
            }

            return ReferencesDebugger.CheckFunction("resource", new object[] { references, logFunc, this, _resource, args });
        }

        // PORTED_RVA: 0x4727000
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return _amount.GetValue();
        }
    }
}
