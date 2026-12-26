// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.Description.ProducerCommunicationBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications.Description
{
    public class ProducerCommunicationBuildingDescription : CommunicationBuildingDescription
    {
        // PORTED_RVA: 0x5f29a58
        public IAmount ProduceAmount { get; }

        // PORTED_RVA: 0x5f29a60
        public ProducerCommunicationBuildingDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ProduceAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("produce_amount", (object)0));
        }
    }
}
