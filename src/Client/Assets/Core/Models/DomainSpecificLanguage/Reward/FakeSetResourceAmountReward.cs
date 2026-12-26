// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FakeSetResourceAmountReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FakeSetResourceAmountReward : Reward, IResourceReward, IReward, ITyped
    {
        // PORTED_RVA: 0x46ed914
        public string ResourceId { get; }

        // PORTED_RVA: 0x46ed91c
        public IAmount Amount { get; }

        // PORTED_RVA: 0x46ed924
        public FakeSetResourceAmountReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ResourceId = descrNode.GetString("resource", string.Empty);
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x46edaac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46edb04
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return 0.0;
        }

        // PORTED_RVA: 0x46edb0c
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(ResourceId))
            {
                logFunc(this, "resource field is empty");
                return false;
            }
            return ReferencesDebugger.CheckFunction("resource", references, logFunc, this, ResourceId, args);
        }
    }
}
