// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetGlobalMapEventTsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetGlobalMapEventTsReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _event;
        private readonly IAmount _tsAmount;

        // PORTED_RVA: 0x472410c
        public SetGlobalMapEventTsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _event = descrNode.GetString("event", string.Empty);
            _tsAmount = BuildTyped<IAmount>(descrNode.GetValue("ts_amount", 0));
        }

        // PORTED_RVA: 0x4724294
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<GlobalMapMovement>("global_map").Events[_event].SetTs(_tsAmount.Generate(entity, arguments));
            return new EmptyRewardResult(Type);
        }
    }
}
