// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions.Descriptions.CommunicationExtensionDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Core.Models.Typed;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications.CommunicationExtensions.Descriptions
{
    public abstract class CommunicationExtensionDescription : TypedDescription, ICommunicationExtensionDescription, IDescription, Identified.IIdentified, ITyped
    {
        // PORTED_RVA: 0x5f28ad0
        protected CommunicationExtensionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        public abstract ICommunicationExtensionController BuildExtension(IBuilding building, IBuildingCommunication communication);
    }
}
