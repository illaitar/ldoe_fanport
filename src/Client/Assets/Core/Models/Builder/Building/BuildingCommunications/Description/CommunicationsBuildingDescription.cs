// PORTED_CLASS: Assets.Core.Models.Builder.Building.BuildingCommunications.Description.CommunicationsBuildingDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Builder.Building.BuildingCommunications.Description
{
    public class CommunicationsBuildingDescription : Models.Description.Description, ICommunicationsBuildingDescription, IDescription, IIdentified
    {
        private readonly HashSet<int> _connectionCells;

        // PORTED_RVA: 0x5f29154
        public IDictionary<string, ICommunicationBuildingDescription> CommunicationDescriptions { get; }

        // PORTED_RVA: 0x5f2915c
        public CommunicationsBuildingDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _connectionCells = descrNode.GetHashSet<int>("connection_cells");
            CommunicationDescriptions = BuildCommunicationsDescription(descrNode.GetNodeList("communications"));
        }

        // PORTED_RVA: 0x5f29768
        public bool IsConnectionCell(int insideBuildingCellIndex)
        {
            return _connectionCells.Count == 0 || _connectionCells.Contains(insideBuildingCellIndex);
        }

        // PORTED_RVA: 0x5f297e4
        public IBuildingCommunications BuildCommunications(IBuilding building, EntityContext context, IDictionary<string, object> initNode)
        {
            return new BuildingCommunications(building, context, this, initNode);
        }

        // PORTED_RVA: 0x5f29868
        public bool ContainsAnyCommunication(ICollection<string> communicationTags)
        {
            return communicationTags.ContainsAny(CommunicationDescriptions.Keys);
        }

        // PORTED_RVA: 0x5f293b4
        private IDictionary<string, ICommunicationBuildingDescription> BuildCommunicationsDescription(IList<IDictionary<string, object>> communicationNodes)
        {
            Dictionary<string, ICommunicationBuildingDescription> result = new Dictionary<string, ICommunicationBuildingDescription>(communicationNodes.Count);
            foreach (IDictionary<string, object> node in communicationNodes)
            {
                ICommunicationBuildingDescription communicationDescription = BuildTypedDescription<ICommunicationBuildingDescription>(node);
                result.Add(communicationDescription.SupplyId, communicationDescription);
            }

            return result;
        }
    }
}
