// PORTED_CLASS: Assets.Core.Models.LocationEventAction.PlayerCharacterRewardLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.LocationEventAction
{
    public class PlayerCharacterRewardLocationEventActionDescription : RewardLocationEventActionDescription
    {
        // PORTED_RVA: 0x5cdebbc
        public PlayerCharacterRewardLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5cdebc0
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            _reward.Award(player.Get<CharacterModel>("character"), arguments);
        }
    }
}
