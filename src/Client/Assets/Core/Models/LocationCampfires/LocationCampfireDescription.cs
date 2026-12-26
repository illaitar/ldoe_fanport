// PORTED_CLASS: Assets.Core.Models.LocationCampfires.LocationCampfireDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.LocationCampfires
{
    public class LocationCampfireDescription : global::Assets.Core.Models.Description.Description
    {
        public IReward EnterTriggerReward { get; private set; }
        public IReward LeaveTriggerReward { get; private set; }
        public IPrice StartPrice { get; private set; }
        public double Duration { get; private set; }

        // PORTED_RVA: 0x5cec4e0
        public LocationCampfireDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            IDictionary<string, object> enterNode = descrNode.GetNode("enter_reward");
            IDictionary<string, object> leaveNode = descrNode.GetNode("leave_reward");
            EnterTriggerReward = FactoryManager.Factory.Build<IReward>(enterNode.GetString("type", ""), enterNode);
            LeaveTriggerReward = FactoryManager.Factory.Build<IReward>(leaveNode.GetString("type", ""), leaveNode);
            IDictionary<string, object> priceNode = descrNode.GetNode("start_price");
            StartPrice = FactoryManager.Factory.Build<IPrice>(priceNode.GetString("type", ""), priceNode);
            Duration = descrNode.GetDouble("duration", 0.0);
        }
    }
}
