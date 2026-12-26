// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.UpdateZombieHuntingContractsLimitReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items;
using Client.Game.Dialogs.EventCalendar.Events.ZombieHunting;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class UpdateZombieHuntingContractsLimitReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _zombieHuntingEventId;
        private readonly IAmount _refreshAmount;

        // PORTED_RVA: 0x4734674
        public UpdateZombieHuntingContractsLimitReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _zombieHuntingEventId = descrNode.GetString("zombie_hunting_event_id", "zombie_hunting");
            _refreshAmount = BuildTyped<IAmount>(descrNode.GetValue("refresh_amount", 1));
        }

        // PORTED_RVA: 0x4734800
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Player.EventCalendar.TryGetModel(_zombieHuntingEventId, out IEventCalendarItemModel model) &&
                model is ZombieHuntingEventCalendarItemModel zombieHuntingModel)
            {
                zombieHuntingModel.RefreshContractLimit((int)_refreshAmount.Generate(entity, arguments));
            }

            return new EmptyRewardResult(Type);
        }
    }
}
