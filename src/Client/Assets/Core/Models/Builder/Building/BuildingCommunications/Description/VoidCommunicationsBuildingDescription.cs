// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.Description.VoidCommunicationsBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications.Description
{
    public class VoidCommunicationsBuildingDescription : ICommunicationsBuildingDescription, IDescription, IIdentified
    {
        private static VoidCommunicationsBuildingDescription _instance;

        // PORTED_RVA: 0x5f2862c
        public static ICommunicationsBuildingDescription Instance => _instance ??= new VoidCommunicationsBuildingDescription();

        // PORTED_RVA: 0x5f2a09c
        public string Id { get; }

        // PORTED_RVA: 0x5f2a0a4
        public IDictionary<string, ICommunicationBuildingDescription> CommunicationDescriptions { get; }

        // PORTED_RVA: 0x5f2a0ac
        public bool IsConnectionCell(int insideBuildingCellIndex)
        {
            return false;
        }

        // PORTED_RVA: 0x5f2a010
        private VoidCommunicationsBuildingDescription()
        {
            CommunicationDescriptions = new Dictionary<string, ICommunicationBuildingDescription>(0);
        }

        // PORTED_RVA: 0x5f2a0b4
        public IBuildingCommunications BuildCommunications(IBuilding building, EntityContext context, IDictionary<string, object> initNode)
        {
            return VoidBuildingCommunications.Instance;
        }

        // PORTED_RVA: 0x5f2a0b8
        public bool ContainsAnyCommunication(ICollection<string> communicationTags)
        {
            return false;
        }
    }
}
