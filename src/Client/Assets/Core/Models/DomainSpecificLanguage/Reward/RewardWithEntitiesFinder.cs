// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithEntitiesFinder
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.EntitiesFinders;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RewardWithEntitiesFinder : Reward
    {
        private readonly IEntitiesFinder _entitiesFinder;
        private readonly IReward _reward;

        // PORTED_RVA: 0x471bbcc
        public RewardWithEntitiesFinder(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _entitiesFinder = BuildTypedDescription<IEntitiesFinder>(descrNode.GetNode("entities_finder"));
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x471bcc8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            List<IRewardResult> results = new List<IRewardResult>();
            IEither<IValue, IValue> success = global::Models.Extensions.ValueExtensions.Consts.EmptyRight;
            foreach (IEntity target in _entitiesFinder.GetEntities(entity, arguments))
            {
                IRewardResult result = _reward.Award(target, arguments);
                if (result.Success.IsLeft && success.IsRight)
                {
                    success = result.Success;
                }

                results.Add(result);
            }

            return new CompositeRewardResult(Type, results, success);
        }
    }
}
