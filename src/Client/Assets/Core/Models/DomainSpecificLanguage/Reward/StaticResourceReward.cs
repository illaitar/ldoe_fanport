// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StaticResourceReward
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
    public class StaticResourceReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resource;
        private readonly DoublePrivate _amount;

        public double Amount
        {
            // PORTED_RVA: 0x4730bec
            get => _amount.GetValue();
        }

        public string ResourceId
        {
            // PORTED_RVA: 0x4730c04
            get => _resource;
        }

        // PORTED_RVA: 0x4730c0c
        public StaticResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", string.Empty);
            _amount = new DoublePrivate(descrNode.GetDouble("amount", 0.0));
        }

        // PORTED_RVA: 0x4730d14
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IResourceCollection>("resources")[_resource].AddAmount(_amount.GetValue());
            StaticResourceRewardResult result = new StaticResourceRewardResult(Type, _resource, _amount.GetValue());
            result.SetViewId(ViewId);
            return result;
        }

        // PORTED_RVA: 0x4730f70
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return _amount.GetValue();
        }

        // PORTED_RVA: 0x4730f88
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
