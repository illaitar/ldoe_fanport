// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.Description.ConsumerCommunicationBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications.Description
{
    public class ConsumerCommunicationBuildingDescription : CommunicationBuildingDescription
    {
        // PORTED_RVA: 0x5f298e4
        public IAmount ConsumeAmount { get; }

        // PORTED_RVA: 0x5f298ec
        public ConsumerCommunicationBuildingDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ConsumeAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("consume_amount", (object)0));
        }
    }
}
