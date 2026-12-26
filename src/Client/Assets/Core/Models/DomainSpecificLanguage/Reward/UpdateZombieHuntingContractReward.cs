// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.UpdateZombieHuntingContractReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items;
using Client.Game.Dialogs.EventCalendar.Events.ZombieHunting;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class UpdateZombieHuntingContractReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _zombieHuntingEventId;

        // PORTED_RVA: 0x4734498
        public UpdateZombieHuntingContractReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _zombieHuntingEventId = descrNode.GetString("zombie_hunting_event_id", "zombie_hunting");
        }

        // PORTED_RVA: 0x4734528
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Player.EventCalendar.TryGetModel(_zombieHuntingEventId, out IEventCalendarItemModel model) &&
                model is ZombieHuntingEventCalendarItemModel zombieHuntingModel)
            {
                zombieHuntingModel.UpdateContract();
            }

            return new EmptyRewardResult(Type);
        }
    }
}
