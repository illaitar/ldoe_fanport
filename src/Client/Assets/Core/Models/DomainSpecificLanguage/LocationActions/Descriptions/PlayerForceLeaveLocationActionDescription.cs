// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PlayerForceLeaveLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PlayerForceLeaveLocationActionDescription : DelayLocationActionDescription
    {
        public string LocationId
        {
            // PORTED_RVA: 0x45e10c4
            get;
        }

        public int LevelNumber
        {
            // PORTED_RVA: 0x45e10cc
            get;
        }

        public string EntranceId
        {
            // PORTED_RVA: 0x45e10d4
            get;
        }

        public IReward BeforeEnterLocationReward
        {
            // PORTED_RVA: 0x45e10dc
            get;
        }

        // PORTED_RVA: 0x45e10e4
        public PlayerForceLeaveLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LocationId = descrNode.GetString("location_id", string.Empty);
            LevelNumber = descrNode.GetInt("level_number");
            EntranceId = descrNode.GetString("entrance_id", string.Empty);
            BeforeEnterLocationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("before_enter_location_reward"));
        }
    }
}
