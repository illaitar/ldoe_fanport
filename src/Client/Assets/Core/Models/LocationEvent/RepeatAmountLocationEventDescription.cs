// PORTED_CLASS: Assets.Core.Models.LocationEvent.RepeatAmountLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class RepeatAmountLocationEventDescription : SingleLocationEventDescription
    {
        public IAmount Amount { get; }

        // PORTED_RVA: 0x5ce9e68
        public IRequirement PlayerRequirement { get; }

        // PORTED_RVA: 0x5ce9e70
        public IRequirement LocationRequirement { get; }

        // PORTED_RVA: 0x5ce9e78
        public RepeatAmountLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> amountNode = descrNode.GetNode("amount");
            Amount = FactoryManager.Factory.Build<IAmount>(amountNode.GetString("type", ""), new object[] { amountNode });
            IDictionary<string, object> playerRequirementNode = descrNode.GetNode("player_requirement");
            PlayerRequirement = FactoryManager.Factory.Build<IRequirement>(playerRequirementNode.GetString("type", ""), new object[] { playerRequirementNode });
            IDictionary<string, object> locationRequirementNode = descrNode.GetNode("location_requirement");
            LocationRequirement = FactoryManager.Factory.Build<IRequirement>(locationRequirementNode.GetString("type", ""), new object[] { locationRequirementNode });
        }
    }
}
