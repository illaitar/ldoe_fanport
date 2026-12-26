// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public abstract class Reward : IReward, ITyped
    {
        // PORTED_RVA: 0x4719be4
        public string Type { get; }

        // PORTED_RVA: 0x4719bec
        public string ViewId { get; }

        // PORTED_RVA: 0x4719bf4
        public IDictionary<string, object> AdditionalData { get; }

        // PORTED_RVA: 0x4719b34
        [Conditional("LDOE_DEVELOP")]
        private void DebugAward()
        {
        }

        // PORTED_RVA: 0x4719b38
        [Conditional("LDOE_DEVELOP")]
        private void SetupDebug(IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x4719b3c
        [Conditional("LDOE_DEVELOP")]
        protected virtual void ValidateOnBuild(IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x4719b40
        public bool StartValidate(References references, ReferencesLogFunc logFunc)
        {
            return Validate(references, logFunc, new Dictionary<string, object>());
        }

        // PORTED_RVA: 0x4719bdc
        public virtual bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            return true;
        }

        // PORTED_RVA: 0x46f1ebc
        protected Reward(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", "");
            ViewId = descrNode.GetString("view_id", "");
            AdditionalData = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("additional_data"));
            SetupDebug(descrNode);
            ValidateOnBuild(descrNode);
        }

        // PORTED_RVA: 0x4719bfc
        public IRewardResult Award(IEntity entity, IArguments arguments = null)
        {
            DebugAward();
            return OnAward(entity, arguments);
        }

        // PORTED_RVA: 0x4719c08
        // PORTED_RVA: 0x4719e00
        // PORTED_RVA: 0x471a174
        public async IAwaiter<IRewardResult> AwardAsync(IEntity entity, IArguments arguments = null)
        {
            DebugAward();
            return await OnAwardAsync(entity, arguments);
        }

        protected abstract IRewardResult OnAward(IEntity entity, IArguments arguments = null);

        // PORTED_RVA: 0x4719d04
        // PORTED_RVA: 0x471a1cc
        // PORTED_RVA: 0x471a2ec
#pragma warning disable 1998
        protected virtual async IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            return OnAward(entity, arguments);
        }
#pragma warning restore 1998

        // PORTED_RVA: 0x681e494
        protected T BuildTypedDescription<T>(IDictionary<string, object> node)
        {
            return FactoryManager.Factory.Build<T>(node.GetString("type", ""), node);
        }

        // PORTED_RVA: 0x681e18c
        protected T BuildDescription<T>(params object[] param)
        {
            return FactoryManager.Factory.Build<T>(param);
        }

        // PORTED_RVA: 0x681e310
        protected T BuildTyped<T>(params object[] param)
        {
            return FactoryManager.Factory.Build<T>(param);
        }
    }
}
