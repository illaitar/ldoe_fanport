// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.GameEventReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class GameEventReward : Reward
    {
        private readonly string _event;

        // PORTED_RVA: 0x46f3bc8
        public GameEventReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _event = descrNode.GetString("event", string.Empty);
        }

        // PORTED_RVA: 0x46f3c54
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.ModelView.GameEventsManager.TriggerEvent(_event);
            return new EmptyRewardResult(Type);
        }
    }
}
