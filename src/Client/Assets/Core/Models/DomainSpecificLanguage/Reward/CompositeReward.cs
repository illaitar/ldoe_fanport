// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompositeReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompositeReward : Reward
    {
        // PORTED_RVA: 0x46dc93c
        public IList<IReward> Rewards { get; }

        // PORTED_RVA: 0x46dc944
        public CompositeReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Rewards = new List<IReward>();
            foreach (IDictionary<string, object> rewardNode in descrNode.GetNodeList("rewards"))
            {
                Rewards.Add(FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", ""), rewardNode));
            }
        }

        // PORTED_RVA: 0x46dce20
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            List<IRewardResult> results = new List<IRewardResult>();
            IEither<IValue, IValue> success = global::Models.Extensions.ValueExtensions.Consts.EmptyRight;
            foreach (IReward reward in Rewards)
            {
                IRewardResult result = reward.Award(entity, arguments);
                if (result.Success.IsLeft && success.IsRight)
                {
                    success = result.Success;
                }
                results.Add(result);
            }
            CompositeRewardResult compositeResult = new CompositeRewardResult(Type, results, success);
            compositeResult.SetViewId(ViewId);
            return compositeResult;
        }

        // PORTED_RVA: 0x46dd494
        // PORTED_RVA: 0x46dd918
        // PORTED_RVA: 0x46de3a8
        protected override async IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            List<IRewardResult> results = new List<IRewardResult>();
            IEither<IValue, IValue> success = global::Models.Extensions.ValueExtensions.Consts.EmptyRight;
            foreach (IReward reward in Rewards)
            {
                IRewardResult result = await reward.AwardAsync(entity, arguments);
                if (result.Success.IsLeft && success.IsRight)
                {
                    success = result.Success;
                }
                results.Add(result);
            }
            CompositeRewardResult compositeResult = new CompositeRewardResult(Type, results, success);
            compositeResult.SetViewId(ViewId);
            return compositeResult;
        }

        // PORTED_RVA: 0x46dd594
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool valid = true;
            foreach (IReward reward in Rewards)
            {
                valid &= ((Reward)reward).Validate(references, logFunc, new Dictionary<string, object>(args));
            }
            return valid;
        }
    }
}
