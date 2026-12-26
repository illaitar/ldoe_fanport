// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StartLocationEventReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LocationEvent;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class StartLocationEventReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _eventId;

        // PORTED_RVA: 0x472d6d8
        public StartLocationEventReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _eventId = descrNode.GetString("event_id", string.Empty);
        }

        // PORTED_RVA: 0x472d768
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Player.GlobalMapMovement.IsInsideLocation && entity.Context.Location != null)
            {
                if (entity.Context.Location.Events.TryGetValue(_eventId, out ILocationEvent locationEvent) &&
                    TryConvertActionToManualStart(locationEvent, out ManualStartLocationEvent manualStartLocationEvent))
                {
                    manualStartLocationEvent.Start();
                }
            }

            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x472d9ec
        private bool TryConvertActionToManualStart(ILocationEvent locationEvent, out ManualStartLocationEvent manualStartLocationEvent)
        {
            int attempts = 12;
            while (locationEvent is ExternalLocationEvent externalEvent)
            {
                attempts--;
                if (attempts == 0)
                {
                    manualStartLocationEvent = null;
                    return false;
                }

                locationEvent = externalEvent.LocationEvent;
            }

            manualStartLocationEvent = locationEvent as ManualStartLocationEvent;
            return manualStartLocationEvent != null;
        }
    }
}
