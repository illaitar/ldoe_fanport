// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PlaceMineLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PlaceMineLocationActionDescription : SimpleLocationActionDescription
    {
        public string MineObjectId
        {
            // PORTED_RVA: 0x45e0ad0
            get;
        }

        public string PlayerOwnerTrigger
        {
            // PORTED_RVA: 0x45e0ad8
            get;
        }

        public string RewardId
        {
            // PORTED_RVA: 0x45e0ae0
            get;
        }

        public bool SendAnalytics
        {
            // PORTED_RVA: 0x45e0ae8
            get;
        }

        public double Delay
        {
            // PORTED_RVA: 0x45e0af0
            get
            {
                return 3.8f;
            }
        }

        public double PlaceDelay
        {
            // PORTED_RVA: 0x45e0afc
            get
            {
                return 0.9f;
            }
        }

        // PORTED_RVA: 0x45e0b08
        public PlaceMineLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MineObjectId = descrNode.GetString("mine_object_id", string.Empty);
            PlayerOwnerTrigger = descrNode.GetString("player_owner_trigger", string.Empty);
            RewardId = descrNode.GetString("reward_id", string.Empty);
            SendAnalytics = descrNode.GetBool("send_analytics", true);
        }
    }
}
