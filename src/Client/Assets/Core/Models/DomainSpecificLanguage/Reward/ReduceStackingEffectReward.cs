// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ReduceStackingEffectReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.Resources.Behaviour;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ReduceStackingEffectReward : Reward
    {
        private readonly string _resourceId;
        private readonly int? _stacks;
        private readonly StackingStatBehaviour.ResourceDecreaseMethod _resourceDecreaseMethod;

        // PORTED_RVA: 0x4710e5c
        public ReduceStackingEffectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resourceId = descrNode.GetString("resource", "");
            _stacks = descrNode.ContainsKey("stacks") ? descrNode.GetInt("stacks", 0) : null;
            _resourceDecreaseMethod = descrNode.GetEnum<StackingStatBehaviour.ResourceDecreaseMethod>("resource_decrease_method", StackingStatBehaviour.ResourceDecreaseMethod.Proportional).Value;
        }

        // PORTED_RVA: 0x471106c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            StackingStatBehaviour behaviour = ((CharacterModel)entity).StatsBehaviours.FindBehaviour<StackingStatBehaviour>(_resourceId);
            if (behaviour != null)
            {
                behaviour.ReduceStacks(_stacks, _resourceDecreaseMethod);
            }

            return EmptyRewardResult.Instance;
        }
    }
}
