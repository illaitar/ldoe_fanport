// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions.Descriptions.WorkbenchCommunicationExtensionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions.Descriptions
{
    public class WorkbenchCommunicationExtensionDescription : CommunicationExtensionDescription
    {
        // PORTED_RVA: 0x5f28ad8
        public WorkbenchCommunicationExtensionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f28ae0
        public override ICommunicationExtensionController BuildExtension(IBuilding building, IBuildingCommunication communication)
        {
            return new WorkbenchCommunicationExtension(building, communication);
        }
    }
}
