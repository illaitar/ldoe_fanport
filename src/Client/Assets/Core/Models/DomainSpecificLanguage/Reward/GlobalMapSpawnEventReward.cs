// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.GlobalMapSpawnEventReward
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class GlobalMapSpawnEventReward : Reward
    {
        private readonly string _eventDescriptionId;

        // PORTED_RVA: 0x46f403c
        public GlobalMapSpawnEventReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _eventDescriptionId = descrNode.GetString("event_description_id", string.Empty);
        }

        // PORTED_RVA: 0x46f40c8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            GlobalMapMovement globalMapMovement = entity.Context.Player.GlobalMapMovement;
            KeyValuePair<GlobalMapLocationDescription, GlobalMapMovement.PossibleEvent>? eventPair = globalMapMovement.TryGetEvent(_eventDescriptionId);
            if (eventPair.HasValue)
            {
                globalMapMovement.SpawnEventBehaviour(eventPair.Value.Key, eventPair.Value.Value);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
