// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RepeatedReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class RepeatedReward : Reward
    {
        private readonly IAmount _amount;
        private readonly IReward _reward;

        // PORTED_RVA: 0x471511c
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x4715124
        public IReward Reward => _reward;

        // PORTED_RVA: 0x471512c
        public RepeatedReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x47152bc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            List<IRewardResult> results = new List<IRewardResult>();
            int count = (int)_amount.Generate(entity, arguments);
            IEither<IValue, IValue> success = global::Models.Extensions.ValueExtensions.Consts.EmptyRight;
            for (int i = 0; i < count; i++)
            {
                IRewardResult result = _reward.Award(entity, arguments);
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
